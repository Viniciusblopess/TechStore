using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TechStore.Web.Binding;

public sealed class FlexibleDecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None)
            return Task.CompletedTask;

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
        var text = valueResult.FirstValue?.Trim();

        if (string.IsNullOrEmpty(text))
        {
            if (bindingContext.ModelMetadata.IsReferenceOrNullableType)
                bindingContext.Result = ModelBindingResult.Success(null);
            else
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Informe um valor numérico.");

            return Task.CompletedTask;
        }

        text = text.Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("\u00A0", string.Empty, StringComparison.Ordinal);

        var commaIndex = text.LastIndexOf(',');
        var dotIndex = text.LastIndexOf('.');

        if (commaIndex >= 0 && dotIndex >= 0)
        {
            if (commaIndex > dotIndex)
                text = text.Replace(".", string.Empty, StringComparison.Ordinal).Replace(',', '.');
            else
                text = text.Replace(",", string.Empty, StringComparison.Ordinal);
        }
        else if (commaIndex >= 0)
        {
            text = text.Replace(',', '.');
        }

        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            var normalizedValue = value.ToString(CultureInfo.InvariantCulture);
            bindingContext.ModelState.SetModelValue(
                bindingContext.ModelName,
                new ValueProviderResult(normalizedValue, valueResult.Culture));
            bindingContext.Result = ModelBindingResult.Success(value);
        }
        else
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Informe um valor numérico válido.");

        return Task.CompletedTask;
    }
}
