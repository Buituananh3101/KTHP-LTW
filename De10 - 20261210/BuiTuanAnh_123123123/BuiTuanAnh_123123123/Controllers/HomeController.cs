using BuiTuanAnh_123123123.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BuiTuanAnh_123123123.Controllers
{
    public class HomeController : Controller
    {
        private OnlineShopContext db;
        public HomeController(OnlineShopContext context) { db = context; }

        public IActionResult Loc(int id)
        {
            List<SanPham> sp;
            if (id == 0)
            {
                sp = db.SanPhams
                .Where(p => p.Available == true)
                .ToList();
                return PartialView("BuiTuanAnh_MainContent", sp);
            }
            else
            {
                sp = db.SanPhams
                .Where(p => p.CategoryId==id)
                .ToList();
                return PartialView("BuiTuanAnh_MainContent", sp);
            }
        }
        public IActionResult Index()
        {
            var sp = db.SanPhams
                .Where(p=>p.Available==true)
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
