using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class FeaturedProductsController : BaseController
    {
        public FeaturedProductsController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult FirstSideProducts()
        {
            return View();
        }
        public IActionResult SecondSideProducts()
        {
            return View();
        }
        public IActionResult ThirdSideProducts()
        {
            return View();
        }
        public IActionResult FourthSideProducts()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetMainCategoryWithAllProducts([FromBody] List<ServiceParameterObject> parameters)
        {

            var url = ServiceUrl + "ProductCategoryService/GetMainCategoryWithAllProducts";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new
                {
                    Status = false,
                    Message = apiResult.Message ?? "Herhangi bir ürün bilgisi bulunamadı."
                });
        }

        [HttpPost]
        public JsonResult ToggleProductIsFeatured([FromBody] List<ServiceParameterObject> parameters)
        {

            var url = ServiceUrl + "ProductService/ToggleProductIsFeatured";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
                return Json(new { status = true });
            else
                return Json(new { status = false, message = apiResult.Message });
        }


        [HttpPost]
        public JsonResult GetMainCategories()
        {

            var url = ServiceUrl + "ProductCategoryService/GetMainCategories";

            var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else

                return Json(new
                {
                    Status = false,
                    Message = apiResult.Message ?? "Ana kategoriler bulunamadı."
                });
        }



        [HttpPost]
        public JsonResult GetCurrentSlotSetting([FromBody] List<ServiceParameterObject> parameters)
        {
            // API'deki "HomePageCategorySettingService/GetSlotSetting" adresini hedefliyoruz
            // Eğer API Controller'ının adı farklıysa burayı düzeltmen gerekir.
            var url = ServiceUrl + "HomePageCategorySettingService/GetSlotSetting";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            // Sonucu olduğu gibi JS'e yolluyoruz
            return Json(apiResult);
        }


        [HttpPost]
        public JsonResult SaveCurrentSlotSetting([FromBody] List<ServiceParameterObject> parameters)
        {
            // API'deki "HomePageCategorySettingService/SaveSlotSetting" adresini hedefliyoruz
            var url = ServiceUrl + "HomePageCategorySettingService/SaveSlotSetting";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            // Sonucu olduğu gibi JS'e yolluyoruz
            return Json(apiResult);
        }
    }

}