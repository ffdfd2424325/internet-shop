using System.ComponentModel.DataAnnotations;

namespace InternetShop.Models;

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public Cart Cart { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
    public int Quantity { get; set; }

    [Required]
    public decimal Price { get; set; }

    public decimal SubTotal => Quantity * Price;
} 