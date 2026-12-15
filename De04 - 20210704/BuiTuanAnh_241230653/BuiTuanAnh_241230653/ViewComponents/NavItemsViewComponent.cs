using BuiTuanAnh_241230653.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuiTuanAnh_241230653.ViewComponents
{
    public class NavItemsViewComponent : ViewComponent
    {
        private readonly OnlineShopContext db;

        public NavItemsViewComponent(OnlineShopContext context)
        {
            db = context;
        }

        public IViewComponentResult Invoke()
        {
            var navItems = db.NavItems.ToList();
            return View(navItems);
        }
    }
}
