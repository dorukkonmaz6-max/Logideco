using Microsoft.AspNetCore.Mvc;

namespace Archideco.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
