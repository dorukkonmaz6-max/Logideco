using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace ADMINPanelArchideco.Controllers
{
    public class AboutUsController : BaseController
    {


        public AboutUsController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllAboutUs()
        {
            var paramList = new List<ServiceParameterObject>();
            var url = ServiceUrl + "AboutUsService/GetAllAboutUs";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Herhangi bir hakkımızda bilgisi bulunamadı." });
        }


        [HttpPost]
        public JsonResult UpdateAboutUsById(int id, string contentTurkish, string contentEnglish, string imageUrl)
        {
            var paramList = new List<ServiceParameterObject>()
                {
                    new ServiceParameterObject("_id", id.ToString()),
                    new ServiceParameterObject("_contentTurkish", contentTurkish),
                    new ServiceParameterObject("_contentEnglish", contentEnglish),
                    new ServiceParameterObject("_imageUrl", imageUrl)
                };


            var url = ServiceUrl + "AboutUsService/UpdateAboutUsById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Güncelleme başarısız." });
        }
    }
}
