using System.ComponentModel.DataAnnotations;
using TechStore.Web.Validation;

namespace TechStore.Web.Models.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(140)]
    [Display(Name = "Nome")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(3000)]
    [Display(Name = "Descrição")]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999.99", ParseLimitsInInvariantCulture = true)]
    [Display(Name = "Preço (R$)")]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    [Display(Name = "Quantidade em estoque")]
    public int StockQuantity { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Categoria")]
    public int CategoryId { get; set; }

    [ProductImageUrl, StringLength(500)]
    [Display(Name = "URL da imagem (opcional)")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Produto ativo")]
    public bool IsActive { get; set; } = true;
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "Nome")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Descrição")]
    public string? Description { get; set; }

    [Display(Name = "Categoria ativa")]
    public bool IsActive { get; set; } = true;
}

public class CartLineViewModel
{
    public int ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string? ImageUrl { get; init; }
    public int Quantity { get; init; }
    public int StockQuantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal Subtotal => UnitPrice * Quantity;
}

public class CartPageViewModel
{
    public IReadOnlyList<CartLineViewModel> Items { get; init; } = Array.Empty<CartLineViewModel>();
    public decimal Total => Items.Sum(item => item.Subtotal);
}

public class CheckoutViewModel
{
    [Required, StringLength(300)]
    [Display(Name = "Endereço para entrega")]
    public string ShippingAddress { get; set; } = string.Empty;
}

public class UpdateOrderStatusViewModel
{
    public int OrderId { get; set; }
    public OrderStatus Status { get; set; }
}
