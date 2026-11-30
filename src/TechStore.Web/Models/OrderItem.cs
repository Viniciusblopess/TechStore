using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Web.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int? ProductId { get; set; }

    [Required, StringLength(140)]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, 100000)]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }

    public Product? Product { get; set; }
}
