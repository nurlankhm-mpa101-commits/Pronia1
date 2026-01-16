using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pronia.Contexts;
using Pronia.ViewModels;
using System.Text.Json;

namespace Pronia.Controllers
{
    public class BasketController : Controller
    {
        private readonly ProniaDbContext _context;

        public BasketController(ProniaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            string basket = Request.Cookies["basket"];
            List<BasketItemVM> basketItems = new List<BasketItemVM>();

            if (!string.IsNullOrEmpty(basket))
            {
                basketItems = JsonSerializer.Deserialize<List<BasketItemVM>>(basket);

                foreach (var item in basketItems)
                {
                    var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.Id);
                    if (product != null)
                    {
                        item.Name = product.Name;
                        item.Price = product.Price;
                        item.ImagePath = product.ImagePath;
                    }
                }
            }

            return View(basketItems);
        }

        public IActionResult AddBasket(int id)
        {
            string basket = Request.Cookies["basket"];
            List<BasketItemVM> items;

            if (string.IsNullOrEmpty(basket))
            {
                items = new List<BasketItemVM>();
            }
            else
            {
                items = JsonSerializer.Deserialize<List<BasketItemVM>>(basket);
            }

            var existingItem = items.FirstOrDefault(x => x.Id == id);
            if (existingItem == null)
            {
                items.Add(new BasketItemVM { Id = id, Count = 1 });
            }
            else
            {
                existingItem.Count++;
            }

            Response.Cookies.Append("basket", JsonSerializer.Serialize(items), new CookieOptions 
            { 
                Expires = DateTimeOffset.Now.AddDays(7) 
            });

            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}