using BuiTuanAnh_241230653_3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace BuiTuanAnh_241230653_3.ViewComponents
{
    public class NavItemsViewComponent : ViewComponent
    {
        private OnlineShopContext db;
        public NavItemsViewComponent(OnlineShopContext context)
        {
            db = context;
        }
        public IViewComponentResult Invoke()
        {
            return View(db.NavItems.ToList());
        }
    }
}
