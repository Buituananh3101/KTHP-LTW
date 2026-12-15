using bta_241230653_de02.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace bta_241230653_de02.Controllers
{
    public class btaHomeController : Controller
    {

        public IActionResult btaAbout()
        {
            return View();
        }
        public IActionResult btaIndex()
        {
            return View();
        }

        public IActionResult btaPrivacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult btaError()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
