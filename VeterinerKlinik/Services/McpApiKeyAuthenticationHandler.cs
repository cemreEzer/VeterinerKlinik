using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace VeterinerKlinik.Services
{
    /// <summary>
    /// MCP istemcilerinin (ör. MCP Inspector) Identity çerezine sahip olmadan,
    /// yapılandırılmış bir API anahtarı ve kullanıcı e-postası ile kimlik
    /// doğrulaması yapmasını sağlar. Böylece MCP ucu yetkilendirme ile korunur ve
    /// araçlar yalnızca ilgili kullanıcının verisini döndürür.
    /// </summary>
    public class McpApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "McpApiKey";
        public const string ApiKeyHeader = "X-Mcp-Api-Key";
        public const string UserEmailHeader = "X-Mcp-User-Email";

        private readonly IConfiguration _configuration;

        public McpApiKeyAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IConfiguration configuration)
            : base(options, logger, encoder)
        {
            _configuration = configuration;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var configuredKey = _configuration["Mcp:ApiKey"];

            if (string.IsNullOrWhiteSpace(configuredKey))
            {
                // API anahtarı tanımlı değilse bu şema kimlik doğrulamaz;
                // istek diğer şemalara (Identity çerezi) bırakılır.
                return AuthenticateResult.NoResult();
            }

            if (!Request.Headers.TryGetValue(ApiKeyHeader, out var providedKey) ||
                !string.Equals(providedKey.ToString(), configuredKey, StringComparison.Ordinal))
            {
                return AuthenticateResult.NoResult();
            }

            var email = _configuration["Mcp:UserEmail"];

            if (string.IsNullOrWhiteSpace(email))
            {
                return AuthenticateResult.Fail("MCP kullanıcı e-postası yapılandırılmamış.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return AuthenticateResult.Fail($"{UserEmailHeader} başlığı gereklidir.");
            }

            var userManager = Context.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return AuthenticateResult.Fail("Belirtilen e-posta ile kullanıcı bulunamadı.");
            }

            var roles = await userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName ?? email),
                new(ClaimTypes.Email, email)
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var identity = new ClaimsIdentity(claims, SchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, SchemeName);

            return AuthenticateResult.Success(ticket);
        }
    }
}
