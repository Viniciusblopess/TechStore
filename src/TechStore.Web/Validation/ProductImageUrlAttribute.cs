using System.ComponentModel.DataAnnotations;

namespace TechStore.Web.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class ProductImageUrlAttribute : ValidationAttribute
{
    public ProductImageUrlAttribute()
        : base("Informe uma URL HTTP/HTTPS ou um caminho dentro de /images/products/.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null) return true;
        if (value is not string candidate) return false;

        candidate = candidate.Trim();
        if (candidate.Length == 0) return true;

        if (candidate.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase))
        {
            var decodedPath = Uri.UnescapeDataString(candidate);
            return !decodedPath.Contains('\\')
                && !decodedPath.Contains('?')
                && !decodedPath.Contains('#')
                && !decodedPath.Split('/').Any(segment => segment is "." or "..");
        }

        return Uri.TryCreate(candidate, UriKind.Absolute, out var uri)
            && (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
                || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase));
    }
}
