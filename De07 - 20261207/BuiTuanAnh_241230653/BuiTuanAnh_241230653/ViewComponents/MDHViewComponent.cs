using BuiTuanAnh_241230653.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuiTuanAnh_241230653.ViewComponents
{
    public class MDHViewComponent : ViewComponent
    {
        private OnlineShopContext db;
        public MDHViewComponent(OnlineShopContext context) { db = context; }
        public IViewComponentResult Invoke()
        {
            return View(db.MucDieuHuongs.ToList());
        }
    }
}
