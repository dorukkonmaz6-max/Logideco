using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Collections.Generic;

namespace ADMINPanelArchideco.Controllers
{
    public class FAQController : BaseController
    {
        public FAQController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult FAQEdit()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllFaqs()
        {
            var url = ServiceUrl + "FaqService/GetAllFaqs";
            var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());
            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "SSS bilgileri getirilemedi." });
            }
        }

        [HttpPost]
        public JsonResult DeleteFaqById([FromBody] int id)
        {
            var url = ServiceUrl + "FaqService/DeleteFaqById";

            var parameters = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", id.ToString())
            };

            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "SSS silme işlemi başarısız." });
            }
        }

        [HttpPost]
        public JsonResult UpdateFaqById([FromBody] List<ServiceParameterObject> parameters)
        {
            var id = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;
            var questionTurkish = parameters.FirstOrDefault(p => p.Key == "_questionTurkish")?.Value;
            var answerTurkish = parameters.FirstOrDefault(p => p.Key == "_answerTurkish")?.Value;
            var questionEnglish = parameters.FirstOrDefault(p => p.Key == "_questionEnglish")?.Value;
            var answerEnglish = parameters.FirstOrDefault(p => p.Key == "_answerEnglish")?.Value;

            var paramList = new List<ServiceParameterObject>()
                {
                    new ServiceParameterObject("_id", id),
                    new ServiceParameterObject("_questionTurkish", questionTurkish),
                    new ServiceParameterObject("_questionEnglish", questionEnglish),
                    new ServiceParameterObject("_answerTurkish", answerTurkish),
                    new ServiceParameterObject("_answerEnglish", answerEnglish),
                };

            var url = ServiceUrl + "FaqService/UpdateFaqById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "SSS güncelleme işlemi başarısız." });
            }
        }

        [HttpPost]
        public JsonResult GetFaqById([FromBody] List<ServiceParameterObject> parameters)
        {
            var id = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;

            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", id),
            };

            var url = ServiceUrl + "FaqService/GetFaqById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "SSS bilgisi getirilemedi." });
            }
        }



        [HttpPost]
        public JsonResult AddFaq([FromBody] List<ServiceParameterObject> parameters)
        {
            var questionTurkish = parameters.FirstOrDefault(p => p.Key == "_questionTurkish")?.Value;
            var answerTurkish = parameters.FirstOrDefault(p => p.Key == "_answerTurkish")?.Value;
            var questionEnglish = parameters.FirstOrDefault(p => p.Key == "_questionEnglish")?.Value;
            var answerEnglish = parameters.FirstOrDefault(p => p.Key == "_answerEnglish")?.Value;

            var paramList = new List<ServiceParameterObject>()
                {
                    new ServiceParameterObject("_questionTurkish", questionTurkish),
                    new ServiceParameterObject("_questionEnglish", questionEnglish),
                    new ServiceParameterObject("_answerTurkish", answerTurkish),
                    new ServiceParameterObject("_answerEnglish", answerEnglish),
                };

            var url = ServiceUrl + "FaqService/AddFaq";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "SSS ekleme başarısız." });
            }
        }

    }
}
