using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace ADMINPanelArchideco.Controllers
{
    public class FeaturedCompaniesController : BaseController
    {
        // Constructor
        public FeaturedCompaniesController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger)
            : base(env, viewEngine, logger)
        {
        }

        // View sayfası
        public IActionResult Index()
        {
            return View();
        }

        // Tüm öne çıkan firmaları getir
        [HttpPost]
        public JsonResult GetAllFeaturedCompanyDetails()
        {
            var url = ServiceUrl + "FeaturedCompanyService/GetAllFeaturedCompanyDetails";
            var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { status = false, message = "Veriler alınamadı." });
        }

        [HttpPost]
        public JsonResult AddFeaturedCompany([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                if (parameters == null || !parameters.Any())
                    return Json(new { status = false, message = "Parametre listesi boş." });

                var companyIdStr = parameters.FirstOrDefault(p => p.Key == "_companyid")?.Value;
                var displayOrderStr = parameters.FirstOrDefault(p => p.Key == "_displayorder")?.Value;
                var showcaseText = parameters.FirstOrDefault(p => p.Key == "_showcasetext")?.Value ?? "";
                var buttonText = parameters.FirstOrDefault(p => p.Key == "_buttontext")?.Value ?? "";
                var buttonUrl = parameters.FirstOrDefault(p => p.Key == "_buttonurl")?.Value ?? "";

                int companyId = 0; int.TryParse(companyIdStr, out companyId);
                int displayOrder = 1; int.TryParse(displayOrderStr, out displayOrder);

                if (companyId <= 0)
                    return Json(new { status = false, message = "Geçersiz firma." });

                var paramList = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_companyid",    companyId.ToString()),
            new ServiceParameterObject("_displayorder", displayOrder.ToString()),
            new ServiceParameterObject("_showcasetext", showcaseText),
            new ServiceParameterObject("_buttontext",   buttonText),
            new ServiceParameterObject("_buttonurl",    buttonUrl)
        };

                var baseUrl = (ServiceUrl ?? "").TrimEnd('/') + "/";
                var url = baseUrl + "FeaturedCompanyService/AddFeaturedCompany";

                // WebApi JSON (ApiResult) döndürüyor → helper’ının da JSON parse edip ApiResult vermesi lazım
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult == null)
                    return Json(new { status = false, message = "Servisten yanıt alınamadı." });

                // MVC tarafında camelCase döneceğiz ki JS tarafı hep .status/.message ile yakalayabilsin
                return Json(new { status = apiResult.Status, message = apiResult.Message, response = apiResult.Response });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Hata: " + ex.Message });
            }
        }




        // Öne çıkarılmış firmanın aktiflik durumunu güncelle
        [HttpPost]
        public JsonResult UpdateIsActive([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "FeaturedCompanyService/UpdateFeaturedCompanyById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
                return Json(new { status = true, message = "Aktiflik durumu güncellendi." });
            else
                return Json(new { status = false, message = "Aktiflik durumu güncellenirken hata oluştu." });
        }

        // Öne çıkarılmış firmayı sil
        [HttpPost]
        public JsonResult DeleteFeaturedCompany([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "FeaturedCompanyService/DeleteFeaturedCompanyById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
                return Json(new { status = true, message = "Firma öne çıkarılanlardan kaldırıldı." });
            else
                return Json(new { status = false, message = "Firma silinirken hata oluştu." });
        }

        [HttpPost]
        public JsonResult GetFeaturedCompanyDetailById([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "FeaturedCompanyService/GetFeaturedCompanyDetailById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { status = false, message = "Firma bilgisi getirilemedi." });
        }


        [HttpPost]
        public JsonResult UpdateFeaturedCompany([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "FeaturedCompanyService/UpdateFeaturedCompanyById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
                return Json(new { status = true, message = "Firma başarıyla güncellendi." });
            else
                return Json(new { status = false, message = "Firma güncellenirken hata oluştu." });
        }

    }
}
