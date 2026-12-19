using BuiTuanAnh_241230653.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BuiTuanAnh_241230653.Controllers
{
    public class HomeController : Controller
    {
        private OnlineShopContext db;
        public HomeController(OnlineShopContext context) { db = context; }

        public IActionResult search(string id)
        {
            var sp = db.SanPhams
                .Where(p=>p.Name.Contains(id))
                .ToList();
            return PartialView("BuiTuanAnh_MainContent", sp);
        }
        public IActionResult Index()
        {
            var sp = db.SanPhams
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
