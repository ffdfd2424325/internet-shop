using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using InternetShop.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using InternetShop.Models;

public class OrderController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    public OrderController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User);
        var cart = await _context.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null || cart.Items.Count == 0) return RedirectToAction("Index", "Cart");
        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            Total = cart.Total,
            Items = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart.Items);
        cart.Items.Clear();
        cart.Total = 0;
        await _context.SaveChangesAsync();
        return RedirectToAction("Details", new { id = order.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);
        var order = await _context.Orders.Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order == null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> History()
    {
        var userId = _userManager.GetUserId(User);
        var orders = await _context.Orders.Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.UserId == userId).OrderByDescending(o => o.OrderDate).ToListAsync();
        return View(orders);
    }
} 