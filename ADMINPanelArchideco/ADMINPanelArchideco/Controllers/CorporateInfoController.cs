using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class CorporateInfoController : BaseController
    {
        public CorporateInfoController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
