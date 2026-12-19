using BuiTuanAnh_241230653.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Xml.Linq;

namespace BuiTuanAnh_241230653.Controllers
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

        public IActionResult Loc(int id)
        {
            List<Product> sp;
            if (id == 0)
            {
                sp = db.Products
                .Where(p => p.Available == true)
                .ToList();
            }
            else
            {
                sp = db.Products
                .Where(p => p.CategoryId==id)
                .ToList();
            }
            return PartialView("BuiTuanAnh_MainContent", sp);

        }

        public IActionResult Index()
        {
            var sp = db.Products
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
