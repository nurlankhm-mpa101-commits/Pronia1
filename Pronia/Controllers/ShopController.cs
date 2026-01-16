using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pronia.Contexts;

namespace Pronia.Controllers
{
    public class ShopController : Controller
    {
        private readonly ProniaDbContext _context;

        public ShopController(ProniaDbContext context)
        {
            _context = context;
        }

        // Страница со всеми товарами (Магазин)
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        // Страница одного товара (Детали)
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductTags)
                .ThenInclude(pt => pt.Tag)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            // Обязательно оставляем это, чтобы не было ошибки NullReference в Details.cshtml
            ViewBag.Cards = await _context.Cards.ToListAsync();

            return View(product);
        }
    }
}