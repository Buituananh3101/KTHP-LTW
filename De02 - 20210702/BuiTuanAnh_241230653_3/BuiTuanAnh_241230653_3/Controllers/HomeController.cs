using BuiTuanAnh_241230653_3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BuiTuanAnh_241230653_3.Controllers
{
    public class HomeController : Controller
    {
        private OnlineShopContext db;
        public HomeController(OnlineShopContext context) { db = context; }

        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SignUp([Bind("Fullname,Email,Password,RePassword")] Customer cus)
        {
            if (ModelState.IsValid)
            {
                db.Customers.Add(cus);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cus);
        }

        public IActionResult Search(string? kw)
        {
            var sp = db.Products
                .Where(p=>p.Name.Contains(kw))
                .ToList();
            return PartialView("BuiTuanAnh_MainContent", sp);
        }
        public IActionResult Index()
        {
            var sp = db.Products
                .OrderBy(p=>p.UnitPrice)
                .Take(4)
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
