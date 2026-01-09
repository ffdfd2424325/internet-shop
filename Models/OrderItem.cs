namespace InternetShop.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public decimal SubTotal => Quantity * Price;

    // Сохраняем информацию о товаре на момент заказа
    public string ProductName { get; set; }
    public string ProductDescription { get; set; }
} 