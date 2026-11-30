using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TechStore.Web.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(11, MinimumLength = 11)]
    public string CPF { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? TermsAcceptedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
