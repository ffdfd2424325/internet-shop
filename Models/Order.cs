using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InternetShop.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; }

    [Required(ErrorMessage = "Введите имя")]
    [Display(Name = "Имя")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Введите фамилию")]
    [Display(Name = "Фамилия")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "Введите адрес")]
    [Display(Name = "Адрес доставки")]
    public string ShippingAddress { get; set; }

    [Required(ErrorMessage = "Введите город")]
    [Display(Name = "Город")]
    public string City { get; set; }

    [Required(ErrorMessage = "Введите индекс")]
    [Display(Name = "Почтовый индекс")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Индекс должен состоять из 6 цифр")]
    public string PostalCode { get; set; }

    [Required(ErrorMessage = "Введите телефон")]
    [Display(Name = "Телефон")]
    [Phone(ErrorMessage = "Неверный формат телефона")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Введите email")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    public string Email { get; set; }

    [Display(Name = "Дата заказа")]
    public DateTime OrderDate { get; set; }

    [Display(Name = "Статус заказа")]
    public OrderStatus Status { get; set; }

    [Display(Name = "Способ оплаты")]
    public PaymentMethod PaymentMethod { get; set; }

    [Display(Name = "Статус оплаты")]
    public bool IsPaid { get; set; }

    public decimal Total { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public string FullName => $"{FirstName} {LastName}";
    public string FullAddress => $"{ShippingAddress}, {City}, {PostalCode}";
}

public enum OrderStatus
{
    [Display(Name = "Новый")]
    New,
    [Display(Name = "Обработка")]
    Processing,
    [Display(Name = "Отправлен")]
    Shipped,
    [Display(Name = "Доставлен")]
    Delivered,
    [Display(Name = "Отменён")]
    Cancelled
}

public enum PaymentMethod
{
    [Display(Name = "Банковская карта")]
    CreditCard,
    [Display(Name = "При получении")]
    CashOnDelivery
} 