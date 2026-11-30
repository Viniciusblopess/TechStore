using System.ComponentModel.DataAnnotations;
using TechStore.Web.Validation;

namespace TechStore.Web.Models.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(120)]
    [Display(Name = "Nome completo")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required, Cpf]
    [Display(Name = "CPF")]
    public string CPF { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    [Display(Name = "Telefone")]
    public string? PhoneNumber { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Password { get; set; } = string.Empty;

    [Required, Compare(nameof(Password))]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar senha")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [MustBeTrue(ErrorMessage = "É necessário aceitar os termos e a política de privacidade.")]
    [Display(Name = "Aceito os termos de uso e a política de privacidade")]
    public bool AcceptTerms { get; set; }
}

public class LoginViewModel
{
    [Required, EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Manter conectado")]
    public bool RememberMe { get; set; }
}

public class ProfileViewModel
{
    [Required, StringLength(120)]
    [Display(Name = "Nome completo")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required, Cpf]
    [Display(Name = "CPF")]
    public string CPF { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    [Display(Name = "Telefone")]
    public string? PhoneNumber { get; set; }
}
