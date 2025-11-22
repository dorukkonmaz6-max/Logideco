using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class CompanyVideosController : BaseController
    {
        public CompanyVideosController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetVideosByCompanyId([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var companyIdParam = parameters?.FirstOrDefault(p => p.Key == "_companyid");

                if (companyIdParam == null || string.IsNullOrEmpty(companyIdParam.Value))
                {
                    return Json(new { Status = false, Message = "Company ID parametresi bulunamadı." });
                }

                if (!int.TryParse(companyIdParam.Value, out int companyId))
                {
                    return Json(new { Status = false, Message = "Geçersiz Company ID formatı." });
                }

                var paramList = new List<ServiceParameterObject>()
                {
                    new ServiceParameterObject("_companyid", companyId.ToString())
                };

                var url = ServiceUrl + "CompanyVideoService/GetVideosByCompanyId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(apiResult);
                }
                else
                {
                    return Json(new { Status = false, Message = "Videolar bulunamadı." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Bir hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AddCompanyVideo([FromBody] List<ServiceParameterObject> paramList)
        {
            try
            {
                var url = ServiceUrl + "CompanyVideoService/AddCompanyVideo";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Response = apiResult.Response, Message = "Video başarıyla eklendi." });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Video ekleme işlemi başarısız oldu.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }

        [HttpPost]
        public JsonResult UpdateCompanyVideoById([FromBody] List<ServiceParameterObject> paramList)
        {
            try
            {
                var url = ServiceUrl + "CompanyVideoService/UpdateCompanyVideoById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Response = apiResult.Response, Message = "Video başarıyla güncellendi." });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Video güncelleme işlemi başarısız oldu.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }

        [HttpPost]
        public JsonResult DeleteCompanyVideoById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "CompanyVideoService/DeleteCompanyVideoById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Video başarıyla silindi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Video silme işlemi başarısız oldu.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }

        [HttpPost]
        public JsonResult GetCompanyVideoById([FromBody] List<ServiceParameterObject> paramList)
        {
            try
            {
                var url = ServiceUrl + "CompanyVideoService/GetCompanyVideoById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Response = apiResult.Response, Message = "Başarılı" });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Video getirilemedi.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }
    }
}
