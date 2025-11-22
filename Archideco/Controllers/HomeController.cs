using System.Diagnostics;
using Archideco.ApiHelper;
using Archideco.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace Archideco.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {

            var serviceUrl = ServiceUrl+"HomeService/GetHomePageViewModel";

            var parameters = new List<ServiceParameterObject>();
            var homePageReuslt = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            if (homePageReuslt.Status)
            {
                var homePageViewModel = JsonConvert.DeserializeObject<HomePageViewModel>(homePageReuslt.Response);

                return View(homePageViewModel);
            }

            return View();
        }

      

        

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
