using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerKlinik.Data;
using VeterinerKlinik.ModelBinding;
using VeterinerKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Nokta ondalık ayırıcısı Türkçe kültürde yanlış yorumlanmasın.
    options.ModelBinderProviders.Insert(0, new InvariantDecimalModelBinderProvider());
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddCors(options =>
{
    options.AddPolicy("McpCors", policy =>
    {
        // MCP Inspector varsayılan olarak 6274 portunda çalışır.
        policy.WithOrigins("http://localhost:6274")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<ReportingService>();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .AddAuthorizationFilters()
    .WithToolsFromAssembly();

// Identity yapılandırması. Normal kullanıcı kayıtlarında varsayılan (güçlü)
// parola politikası uygulanır.
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// REST API isteklerinde çerez yönlendirmesi yerine doğru HTTP durum kodları döndür.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

// MCP istemcileri için API anahtarı tabanlı kimlik doğrulama şeması.
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpApiKeyAuthenticationHandler>(
        McpApiKeyAuthenticationHandler.SchemeName, null);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("McpAccess", policy =>
    {
        policy.AuthenticationSchemes.Add(IdentityConstants.ApplicationScheme);
        policy.AuthenticationSchemes.Add(McpApiKeyAuthenticationHandler.SchemeName);
        policy.RequireAuthenticatedUser();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Veterinarian", "Member" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    // Not: Eski sürümde test@veteriner.com hesabına her açılışta Admin rolü
    // ekleniyordu. Ödev şartı "yalnızca okul e-postası Admin olmalı" olduğu
    // için bu otomatik yükseltme kaldırıldı; mevcut roller korunur.

    // Ödevde istenen demo Admin hesabı: ogrencinumarasi@sakarya.edu.tr
    // Değerler istenirse yapılandırma ile (Seed:AdminEmail / Seed:AdminPassword)
    // değiştirilebilir; varsayılanlar ödev şartına uygundur.
    var requiredAdminEmail = app.Configuration["Seed:AdminEmail"]
        ?? "b241200016@sakarya.edu.tr";
    var requiredAdminPassword = app.Configuration["Seed:AdminPassword"]
        ?? "sau";

    var requiredAdmin = await userManager.FindByEmailAsync(requiredAdminEmail);

    if (requiredAdmin == null)
    {
        requiredAdmin = new IdentityUser
        {
            UserName = requiredAdminEmail,
            Email = requiredAdminEmail,
            EmailConfirmed = true
        };

        // Demo parolası, genel parola politikası gevşetilmeden yalnızca bu
        // hesap için doğrudan hash'lenir.
        var createResult = await userManager.CreateAsync(requiredAdmin);

        if (createResult.Succeeded)
        {
            requiredAdmin.PasswordHash =
                userManager.PasswordHasher.HashPassword(requiredAdmin, requiredAdminPassword);

            await userManager.UpdateAsync(requiredAdmin);
            await userManager.AddToRoleAsync(requiredAdmin, "Admin");
        }
    }
    else if (!await userManager.IsInRoleAsync(requiredAdmin, "Admin"))
    {
        await userManager.AddToRoleAsync(requiredAdmin, "Admin");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("McpCors");

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapMcp("/mcp").RequireAuthorization("McpAccess");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
