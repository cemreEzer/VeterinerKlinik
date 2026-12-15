using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VeterinerKlinik.ModelBinding
{
    /// <summary>
    /// HTML sayısal alanları her zaman nokta (.) ondalık ayırıcısı ile gönderir.
    /// Sunucu kültürü Türkçe olduğunda "4.2" değeri binlik ayırıcı olarak
    /// yorumlanıp 42'ye dönüşebiliyordu. Bu bağlayıcı hem "4.2" hem "4,2"
    /// biçimlerini doğru şekilde ondalık sayıya çevirir.
    /// </summary>
    public class InvariantDecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);

            var raw = valueResult.FirstValue;

            if (string.IsNullOrWhiteSpace(raw))
            {
                bindingContext.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            raw = raw.Trim();

            if (raw.Contains(',') && raw.Contains('.'))
            {
                // 1.234,56 (Türkçe) biçimi
                raw = raw.Replace(".", string.Empty).Replace(',', '.');
            }
            else if (raw.Contains(','))
            {
                // 4,2 biçimi
                raw = raw.Replace(',', '.');
            }

            if (decimal.TryParse(
                raw,
                NumberStyles.Number | NumberStyles.AllowExponent,
                CultureInfo.InvariantCulture,
                out var value))
            {
                bindingContext.Result = ModelBindingResult.Success(value);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    "Geçerli bir sayı giriniz.");
            }

            return Task.CompletedTask;
        }
    }

    public class InvariantDecimalModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            var modelType = context.Metadata.ModelType;

            if (modelType == typeof(decimal) || modelType == typeof(decimal?))
            {
                return new InvariantDecimalModelBinder();
            }

            return null;
        }
    }
}
