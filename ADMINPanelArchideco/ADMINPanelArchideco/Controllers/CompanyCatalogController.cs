using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class CompanyCatalogController : BaseController
    {
        public CompanyCatalogController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetCatalogsByCompanyId([FromBody] List<ServiceParameterObject> parameters)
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

                var url = ServiceUrl + "CompanyCatalogService/GetCatalogsByCompanyId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                    return Json(apiResult);
                else
                    return Json(new { Status = false, Message = "Kataloglar bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Bir hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AddCompanyCatalog([FromBody] List<ServiceParameterObject> paramList)
        {
            try
            {
                var url = ServiceUrl + "CompanyCatalogService/AddCompanyCatalog";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Response = apiResult.Response, Message = "Katalog başarıyla eklendi." });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Katalog ekleme işlemi başarısız oldu.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }

        [HttpPost]
        public JsonResult UpdateCompanyCatalogById([FromBody] List<ServiceParameterObject> paramList)
        {
            try
            {
                var url = ServiceUrl + "CompanyCatalogService/UpdateCompanyCatalogById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Response = apiResult.Response, Message = "Katalog başarıyla güncellendi." });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Katalog güncelleme işlemi başarısız oldu.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }


        [HttpPost]
        public JsonResult DeleteCompanyCatalogById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "CompanyCatalogService/DeleteCompanyCatalogById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Katalog başarıyla silindi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Katalog silme işlemi başarısız oldu.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }


        [HttpPost]
        public JsonResult GetCompanyCatalogById([FromBody] List<ServiceParameterObject> paramList)
        {
            try
            {
                var url = ServiceUrl + "CompanyCatalogService/GetCompanyCatalogById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Response = apiResult.Response, Message = "Başarılı" });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Katalog getirilemedi.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = $"Sistem hatası: {ex.Message}" });
            }
        }
    }
}
