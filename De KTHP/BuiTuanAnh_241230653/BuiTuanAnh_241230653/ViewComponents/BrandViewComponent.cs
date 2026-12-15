using BuiTuanAnh_241230653.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuiTuanAnh_241230653.ViewComponents
{
    public class BrandViewComponent : ViewComponent
    {
        private OnlineShopContext db;
        public BrandViewComponent(OnlineShopContext context)
        {
            db=context;
        }
        public IViewComponentResult Invoke()
        {
            return View(db.DanhMucs.ToList());
        }
    }
}
