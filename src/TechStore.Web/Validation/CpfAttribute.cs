using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TechStore.Web.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class CpfAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var digits = Regex.Replace(Convert.ToString(value) ?? string.Empty, "\\D", "");
        if (digits.Length != 11 || digits.Distinct().Count() == 1)
            return new ValidationResult("Informe um CPF válido.");

        var first = CalculateDigit(digits[..9], new[] { 10, 9, 8, 7, 6, 5, 4, 3, 2 });
        var second = CalculateDigit(digits[..10], new[] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 });
        return digits[9] - '0' == first && digits[10] - '0' == second
            ? ValidationResult.Success
            : new ValidationResult("Informe um CPF válido.");
    }

    private static int CalculateDigit(string value, int[] weights)
    {
        var sum = value.Select((digit, index) => (digit - '0') * weights[index]).Sum();
        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
