using System.ComponentModel.DataAnnotations;

namespace InternetShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название товара")]
    [Display(Name = "Название")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Введите описание товара")]
    [Display(Name = "Описание")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Введите цену")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
    [Display(Name = "Цена")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Укажите количество на складе")]
    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    [Display(Name = "Количество на складе")]
    public int StockQuantity { get; set; }

    [Display(Name = "Изображение")]
    public string ImageUrl { get; set; }

    [Required(ErrorMessage = "Выберите категорию")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }
    public Category Category { get; set; }

    [Display(Name = "Бренд")]
    public string Brand { get; set; }

    [Display(Name = "Скидка (%)")]
    [Range(0, 100, ErrorMessage = "Скидка должна быть от 0 до 100%")]
    public int? DiscountPercentage { get; set; }

    [Required(ErrorMessage = "Введите артикул товара")]
    [Display(Name = "Артикул")]
    public string Article { get; set; }

    public decimal ActualPrice => DiscountPercentage.HasValue 
        ? Price * (1 - DiscountPercentage.Value / 100M) 
        : Price;

    public bool IsAvailable => StockQuantity > 0;
} 