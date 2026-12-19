using BuiTuanAnh_241230653_1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace BuiTuanAnh_241230653_1.Controllers
{
    public class HomeController : Controller
    {
        private OnlineShopContext db;
        public HomeController(OnlineShopContext context) { db = context; }

        // Mở form thêm mới
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name");   
            return View();
        }

        // Nhận dữ liệu khi bấm nút Create
        [HttpPost]
        public IActionResult Create([Bind("Id,Name,UnitPrice,Image,Available,CategoryId,Description")] Product product)
        {
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            // Bắt buộc nạp lại dropdown khi form bị lỗi
            ViewBag.CategoryId = new SelectList(db.Categories, "Id", "Name");
            return View(product);
        }

        public IActionResult ProductsByCategory(int id)
        {
            var products = db.Products
                             .Where(p => p.CategoryId == id)
                             .ToList();

            return PartialView("BuiTuanAnh_MainContent", products);
        }
        public IActionResult Index()
        {
            var sp = db.Products
                .Where(p=>p.Available==true && p.UnitPrice<=1000)
                .ToList();
            return View(sp);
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
