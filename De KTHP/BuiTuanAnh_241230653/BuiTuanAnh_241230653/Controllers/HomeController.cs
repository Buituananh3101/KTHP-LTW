using BuiTuanAnh_241230653.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BuiTuanAnh_241230653.Controllers
{
    public class HomeController : Controller
    {
        private OnlineShopContext db;
        public HomeController(OnlineShopContext context)
        {
            db = context;
        }
        [HttpPost]
        public IActionResult SignUp(KhachHang cus)
        {
            if (ModelState.IsValid)
            {
                db.KhachHangs.Add(cus);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cus);
        }

        public IActionResult SignUp()
        {
            return View();
        }
        public IActionResult Loc(int id)
        {
            var sp=db.SanPhams
                .Where(p=>p.CategoryId == id)
                .ToList();
            return PartialView("BuiTuanAnh_MainContent", sp);
        }
        public IActionResult Index()
        {
            var sp = db.SanPhams.
                Where(p=>p.Available==true)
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
