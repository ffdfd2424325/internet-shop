using System.Collections.Generic;
using System.Linq;
using System;

namespace InternetShop.Models;

public class Cart
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public List<CartItem> Items { get; set; } = new();
    public decimal Total { get; set; }
    public DateTime LastUpdated { get; set; }

    public void UpdateTotal()
    {
        Total = Items.Sum(item => item.Quantity * item.Product.ActualPrice);
        LastUpdated = DateTime.Now;
    }

    public void AddItem(Product product, int quantity = 1)
    {
        var existingItem = Items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            Items.Add(new CartItem
            {
                ProductId = product.Id,
                Product = product,
                Quantity = quantity,
                Price = product.ActualPrice
            });
        }
        UpdateTotal();
    }

    public void RemoveItem(int productId)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            Items.Remove(item);
            UpdateTotal();
        }
    }

    public void UpdateItemQuantity(int productId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            item.Quantity = quantity;
            UpdateTotal();
        }
    }

    public void Clear()
    {
        Items.Clear();
        UpdateTotal();
    }
} 