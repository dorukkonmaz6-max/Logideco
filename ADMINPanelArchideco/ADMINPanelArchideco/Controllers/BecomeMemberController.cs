using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Collections.Generic;
using System.Linq;

namespace ADMINPanelArchideco.Controllers
{
    public class BecomeMemberController : BaseController
    {
        public BecomeMemberController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllHeroContents()
        {
            var url = ServiceUrl + "HeroContentService/GetAllHeroContents";
            var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "Hero içerik bilgileri getirilemedi." });
            }
        }

        [HttpPost]
        public JsonResult UpdateHeroContentById([FromBody] List<ServiceParameterObject> parameters)
        {
            var id = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;
            var mainTitle = parameters.FirstOrDefault(p => p.Key == "_maintitle")?.Value;
            var buttonText = parameters.FirstOrDefault(p => p.Key == "_buttontext")?.Value;
            var buttonUrl = parameters.FirstOrDefault(p => p.Key == "_buttonurl")?.Value;

            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", id),
                new ServiceParameterObject("_maintitle", mainTitle),
                new ServiceParameterObject("_buttontext", buttonText),
                new ServiceParameterObject("_buttonurl", buttonUrl),
            };

            var url = ServiceUrl + "HeroContentService/UpdateHeroContentById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "Hero içerik güncelleme işlemi başarısız." });
            }
        }
    }
}
