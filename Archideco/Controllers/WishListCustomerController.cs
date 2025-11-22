using Microsoft.AspNetCore.Mvc;

namespace Archideco.Controllers
{
    public class WishListCustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
