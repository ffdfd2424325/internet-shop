using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using InternetShop.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using InternetShop.Models;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    public CartController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var cart = await _context.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null) cart = new Cart { UserId = userId, Items = new List<CartItem>(), Total = 0 };
        return View(cart);
    }

    public async Task<IActionResult> Add(int productId)
    {
        var userId = _userManager.GetUserId(User);
        var cart = await _context.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId, Items = new List<CartItem>(), Total = 0 };
            _context.Carts.Add(cart);
        }
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
        {
            item = new CartItem { ProductId = productId, Product = product, Quantity = 1, Price = product.Price };
            cart.Items.Add(item);
        }
        else
        {
            item.Quantity++;
        }
        cart.Total = cart.Items.Sum(i => i.Price * i.Quantity);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Remove(int itemId)
    {
        var userId = _userManager.GetUserId(User);
        var cart = await _context.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null) return RedirectToAction("Index");
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            cart.Items.Remove(item);
            _context.CartItems.Remove(item);
        }
        cart.Total = cart.Items.Sum(i => i.Price * i.Quantity);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
} 