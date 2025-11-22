using Microsoft.AspNetCore.Mvc;

namespace Archideco.Controllers
{
    public class WishListSellerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
