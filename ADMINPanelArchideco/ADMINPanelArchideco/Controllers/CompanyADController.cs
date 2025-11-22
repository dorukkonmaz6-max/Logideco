using Archideco.ApiHelper;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace ADMINPanelArchideco.Controllers
{
    public class CompanyADController : BaseController
    {
        public CompanyADController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetCurrentShowcase()
        {
            try
            {
                var paramList = new List<ServiceParameterObject>();
                var url = ServiceUrl + "CompanyShowcaseService/GetCurrentShowcase";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status && !string.IsNullOrEmpty(apiResult.Response?.ToString()))
                {
                    var showcaseJson = apiResult.Response.ToString();
                    var showcase = JsonConvert.DeserializeObject<Companyshowcase>(showcaseJson);

                    if (showcase != null)
                    {
                        return Json(new { Status = true, Response = showcase });
                    }
                    else
                    {
                        return Json(new { Status = false, Message = "Vitrin verisi işlenemedi." });
                    }
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Mevcut vitrin bulunamadı." });
                }
            }
            catch (JsonException)
            {
                return Json(new { Status = false, Message = "Veri formatı hatalı." });
            }
            catch (Exception)
            {
                return Json(new { Status = false, Message = "Sistem hatası oluştu." });
            }
        }

        [HttpPost]
        public JsonResult UpdateCompanyShowcase([FromBody] List<ServiceParameterObject> paramList)
        {
            try
            {
                if (paramList == null || !paramList.Any())
                {
                    return Json(new { Status = false, Message = "Parametreler eksik." });
                }

                var url = ServiceUrl + "CompanyShowcaseService/UpdateCompanyShowcaseById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(apiResult);
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Güncelleme başarısız." });
                }
            }
            catch (Exception)
            {
                return Json(new { Status = false, Message = "Güncelleme sırasında hata oluştu." });
            }
        }
    }
}