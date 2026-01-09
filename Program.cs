using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InternetShop.Data;
using InternetShop.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Seed products for ready-to-use shop
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "Ноутбук Lenovo", Article = "NB001", Price = 55000 },
            new Product { Name = "Смартфон Samsung", Article = "PH001", Price = 32000 },
            new Product { Name = "Планшет Apple iPad", Article = "TB001", Price = 45000 },
            new Product { Name = "Монитор LG", Article = "MN001", Price = 17000 },
            new Product { Name = "Клавиатура Logitech", Article = "KB001", Price = 3500 },
            new Product { Name = "Мышь Microsoft", Article = "MS001", Price = 2500 }
        );
        context.SaveChanges();
    }
}

app.Run();
