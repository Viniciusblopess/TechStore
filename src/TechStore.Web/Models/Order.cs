using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Web.Models;

public enum OrderStatus
{
    AguardandoPagamento,
    PagamentoAprovado,
    EmSeparacao,
    Enviado,
    Entregue,
    Cancelado
}

public static class OrderStatusExtensions
{
    public static string DisplayName(this OrderStatus status) => status switch
    {
        OrderStatus.AguardandoPagamento => "Aguardando pagamento",
        OrderStatus.PagamentoAprovado => "Pagamento aprovado",
        OrderStatus.EmSeparacao => "Em separação",
        OrderStatus.Enviado => "Enviado",
        OrderStatus.Entregue => "Entregue",
        OrderStatus.Cancelado => "Cancelado",
        _ => status.ToString()
    };
}

public class Order
{
    public int Id { get; set; }

    [Required]
    public string CustomerId { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Column(TypeName = "decimal(12,2)")]
    public decimal Total { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.AguardandoPagamento;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? Customer { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
