using BuiTuanAnh_241230653.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace BuiTuanAnh_241230653.Controllers
{
    public class HomeController : Controller
    {
        private readonly OnlineShopContext db;

        public HomeController(OnlineShopContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var sp = db.Products
                .OrderByDescending(p => p.UnitPrice)
                .Take(3)
                .ToList();
            return View(sp);
        }

        public IActionResult Search(string? keyword)
        {
            var sp = string.IsNullOrWhiteSpace(keyword)
                ? db.Products.OrderByDescending(p => p.UnitPrice).Take(3).ToList()
                : db.Products.Where(p => p.Name.Contains(keyword)).ToList();

            return PartialView("BuiTuanAnh_MainContent", sp);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Id,Name,UnitPrice,Image,Available,CategoryId,Description")] Product product)
        {
            if (!string.IsNullOrWhiteSpace(product.Id) && db.Products.Any(p => p.Id == product.Id))
            {
                ModelState.AddModelError("Id", "Mã sản phẩm đã tồn tại");
            }

            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
