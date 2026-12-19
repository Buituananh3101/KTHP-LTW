using BuiTuanAnh_123123123.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuiTuanAnh_123123123.ViewComponents
{
    public class DanhMucViewComponent : ViewComponent
    {
        private OnlineShopContext db;
        public DanhMucViewComponent(OnlineShopContext context) { db = context; }
        public IViewComponentResult Invoke()
        {
            return View(db.DanhMucs.ToList());
        }
    }
}
