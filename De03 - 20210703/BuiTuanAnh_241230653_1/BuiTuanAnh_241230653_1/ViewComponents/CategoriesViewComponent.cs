using BuiTuanAnh_241230653_1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;

namespace BuiTuanAnh_241230653_1.ViewComponents
{
    public class CategoriesViewComponent : Microsoft.AspNetCore.Mvc.ViewComponent
    {
        private OnlineShopContext db;
        public CategoriesViewComponent(OnlineShopContext context) { db= context; }
        public IViewComponentResult Invoke()
        {
            return View(db.Categories.ToList());
        }
    }
}
