using System.ComponentModel.DataAnnotations;

namespace InternetShop.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название категории")]
    [Display(Name = "Название категории")]
    public string Name { get; set; }

    [Display(Name = "Описание")]
    public string Description { get; set; }

    [Display(Name = "Изображение")]
    public string ImageUrl { get; set; }

    public ICollection<Product> Products { get; set; }
} 