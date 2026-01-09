using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InternetShop.Models;

namespace InternetShop.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<PaymentInvoice> PaymentInvoices { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка связей
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Cart)
            .WithMany(c => c.Items)
            .HasForeignKey(ci => ci.CartId);

        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Product)
            .WithMany()
            .HasForeignKey(ci => ci.ProductId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId);

        // Настройка начальных данных для категорий
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Электроника", Description = "Электронные устройства и гаджеты", ImageUrl = "/images/categories/electronics.jpg" },
            new Category { Id = 2, Name = "Одежда", Description = "Мужская и женская одежда", ImageUrl = "/images/categories/clothes.jpg" },
            new Category { Id = 3, Name = "Книги", Description = "Художественная и учебная литература", ImageUrl = "/images/categories/books.jpg" },
            new Category { Id = 4, Name = "Спорт", Description = "Спортивный инвентарь и одежда", ImageUrl = "/images/categories/sport.jpg" }
        );

        // Настройка начальных данных для продуктов
        modelBuilder.Entity<Product>().HasData(
            new Product 
            { 
                Id = 1, 
                Name = "Смартфон XPhone", 
                Description = "Мощный смартфон с отличной камерой",
                Price = 29999.99M,
                StockQuantity = 10,
                CategoryId = 1,
                Brand = "XPhone",
                ImageUrl = "/images/products/smartphone.jpg",
                Article = "XP1001"
            },
            new Product 
            { 
                Id = 2, 
                Name = "Джинсы Classic", 
                Description = "Классические джинсы синего цвета",
                Price = 2999.99M,
                StockQuantity = 20,
                CategoryId = 2,
                Brand = "Fashion",
                ImageUrl = "/images/products/jeans.jpg",
                Article = "CL2002"
            },
            new Product 
            { 
                Id = 3, 
                Name = "Чистый код", 
                Description = "Книга по программированию",
                Price = 999.99M,
                StockQuantity = 15,
                CategoryId = 3,
                Brand = "Tech Books",
                ImageUrl = "/images/products/book.jpg",
                Article = "BK3003"
            }
        );
    }
}
