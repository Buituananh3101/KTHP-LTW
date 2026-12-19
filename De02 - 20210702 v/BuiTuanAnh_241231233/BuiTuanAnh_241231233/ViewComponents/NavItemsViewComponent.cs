using BuiTuanAnh_241231233.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuiTuanAnh_241231233.ViewComponents
{
    public class NavItemsViewComponent : ViewComponent
    {
        private OnlineShopContext db;
        public NavItemsViewComponent(OnlineShopContext context) { db = context; }

        public IViewComponentResult Invoke()
        {
            return View(db.NavItems.ToList());
        }
    }
}
