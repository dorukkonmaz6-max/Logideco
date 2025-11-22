using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.JSInterop.Implementation;

namespace ADMINPanelArchideco.Controllers
{
    public class CategoriesController : BaseController
    {
        public CategoriesController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult AddSubCategory([FromBody] List<ServiceParameterObject> _parameters)
        {
            var url = ServiceUrl + "ProductCategoryService/AddSubCategory";
            var apiResult = ApiResult.SendPostRequestFromBody(url, _parameters);

            if (apiResult != null && apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = apiResult?.Message ?? "Alt Kategori Eklenemedi" });
            }
        }



        [HttpPost]
        public JsonResult GetAllCategories()
        {
            var paramlist = new List<ServiceParameterObject>();
            var url = ServiceUrl + "ProductCategoryService/GetAllProductCategories";

            var apiResult = ApiResult.SendPostRequestFromBody(url, paramlist);

            if (apiResult != null && apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = apiResult?.Message ?? "Kategori Bilgisi Bulunamadı" });
            }
        }

        [HttpPost]
        public JsonResult UpdateCategoryById([FromBody] List<ServiceParameterObject> parameters)
        {

            var idStr = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;
            var nameturkish = parameters.FirstOrDefault(p => p.Key == "_nameturkish")?.Value;
            var nameenglish = parameters.FirstOrDefault(p => p.Key == "_nameenglish")?.Value;
            var categoryimageurl = parameters.FirstOrDefault(p => p.Key == "_categoryimageurl")?.Value;


            if (string.IsNullOrEmpty(idStr))
            {
                return Json(new { Status = false, Message = "Güncelleme için Id zorunludur." });
            }

            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", idStr),
                new ServiceParameterObject("_nameturkish", nameturkish),
                new ServiceParameterObject("_nameenglish", nameenglish),
                new ServiceParameterObject("_categoryimageurl", categoryimageurl ?? "https://dummyimage.com/288x288/000/fff&text=Kategori")
            };

            var url = ServiceUrl + "ProductCategoryService/UpdateProductCategoryById";

            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult != null && apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = apiResult?.Message ?? "Kategori güncellenemedi." });
            }
        }


        [HttpPost]
        public JsonResult DeleteCategoryById([FromBody] List<ServiceParameterObject> parameters)
        {
            var idStr = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;

            if (!int.TryParse(idStr, out int id))
            {
                return Json(new ApiResult()
                {
                    Code = 400,
                    Message = "Geçersiz kategori ID",
                    Response = string.Empty,
                    Status = false
                });
            }

            var paramlist = new List<ServiceParameterObject>()
                {
                    new ServiceParameterObject("_id", id.ToString())
                };

            var url = ServiceUrl + "ProductCategoryService/DeleteProductCategoryById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramlist);

            return Json(apiResult);
        }



        [HttpPost]
        public JsonResult AddCategory([FromBody] List<ServiceParameterObject> parameters)
        {
            var nameturkish = parameters.FirstOrDefault(p => p.Key == "_nameturkish")?.Value;
            var nameenglish = parameters.FirstOrDefault(p => p.Key == "_nameenglish")?.Value;
            var categoryimageurl = parameters.FirstOrDefault(p => p.Key == "_categoryimageurl")?.Value;

            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_nameturkish", nameturkish),
                new ServiceParameterObject("_nameenglish", nameenglish),
                new ServiceParameterObject("_categoryimageurl", categoryimageurl ?? "https://dummyimage.com/288x288/000/fff&text=Kategori")
            };

            var url = ServiceUrl + "ProductCategoryService/AddProductCategory";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Kategori ekleme başarısız." });
        }



    }
}
