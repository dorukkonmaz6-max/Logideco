using Archideco.ApiHelper;
using Archideco.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ADMINPanelArchideco.Controllers
{
    public class CompanyProductsController : BaseController
    {

        public CompanyProductsController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index(int id)
        {
            ViewBag.CompanyId = id; 
            return View();
        }

        public IActionResult AddImage(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        public IActionResult SelectProductCategory(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }


        public IActionResult AddProduct(int id)
        {
            ViewBag.CompanyId = id; 
            return View();
        }

        public IActionResult EditProduct(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        public IActionResult EditCategory(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        public IActionResult AddDocument(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        public IActionResult EditOption(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        public IActionResult EditPhoto(int id)
        {
            ViewBag.ProductId = id;
            return View(); ;
        }

        public IActionResult EditDocument(int id)
        {
            ViewBag.ProductId = id;
            return View(); ;
        }

        public IActionResult EditVideo(int id)
        {
            ViewBag.ProductId = id;
            return View(); ;

        }

        public IActionResult AddProductOptions(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        public  IActionResult AddVideo(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }


        [HttpPost]
        public JsonResult AddProductImage([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductImageService/AddProductImage";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün görseli başarıyla eklendi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün görseli ekleme başarısız.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteImageById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductImageService/DeleteImageById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün görseli başarıyla eklendi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün görseli ekleme başarısız.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetImagesByProductId([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductImageService/GetImagesByProductId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün görseli başarıyla eklendi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün görseli ekleme başarısız.", Response = apiResult.Response });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AddDocument([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductDocumentService/AddProductDocument";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new
                    {
                        Status = true,
                        Message = "Ürün dökümanı başarıyla eklendi.",
                        Response = apiResult.Response
                    });
                }
                else
                {
                    return Json(new
                    {
                        Status = false,
                        Message = apiResult.Message ?? "Ürün dökümanı ekleme başarısız.",
                        Response = apiResult.Response
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = false,
                    Message = "Hata: " + ex.Message
                });
            }
        }

        [HttpPost]
        public JsonResult SaveCategorySelection(int productId, int categoryId)
        {
            var paramList = new List<ServiceParameterObject>()
            {
            new ServiceParameterObject("productId",productId.ToString()),
            new ServiceParameterObject("categoryId",categoryId.ToString())
        };
            var url = ServiceUrl + "CategorySelectionService/SaveCategorySelection";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult != null && apiResult.Status)
            {
                return Json(new { Status = true, Message = "Kategori kaydı başarıyla yapıldı." });
            }
            else
            {
                return Json(new { Status = false, Message = apiResult?.Message ?? "Kategori kaydı sırasında hata oluştu." });
            }
        }

        [HttpPost]
        public JsonResult UpdateCategorySelection(int productId, int categoryId)
        {
            var paramList = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_productId", productId.ToString()),
                new ServiceParameterObject("_categoryId", categoryId.ToString())
            };
            var url = ServiceUrl + "CategorySelectionService/UpdateCategorySelection";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
    
            if (apiResult != null && apiResult.Status)
            {
                return Json(new { Status = true, Message = "Kategori güncellendi." });
            }
            else
            {
                return Json(new { Status = false, Message = apiResult?.Message ?? "Kategori güncellenemedi." });
            }
        }

        [HttpPost]
        public JsonResult GetProductsByCompanyId([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var companyIdParam = parameters?.FirstOrDefault(p => p.Key == "_companyId");
                if (companyIdParam == null || string.IsNullOrEmpty(companyIdParam.Value))
                {
                    return Json(new { Status = false, Message = "CompanyId parametresi eksik." });
                }

                var paramList = new List<ServiceParameterObject>()
                {
                    new ServiceParameterObject("_companyId", companyIdParam.Value)
                };

                var url = ServiceUrl + "ProductService/GetProductsByCompanyId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(apiResult);
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürünler getirilemedi." });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AddNewProduct([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductService/AddNewProduct";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün başarıyla eklendi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün ekleme başarısız.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateProduct([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductService/UpdateProduct";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün başarıyla güncellendi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün güncelleme başarısız.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteProduct([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductService/DeleteProduct";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün başarıyla silindi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün silme başarısız.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetProductById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductService/GetProductById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün başarıyla getirildi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün getirilemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateProductCategoryById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductCategoryService/UpdateProductCategoryById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün kategorisi getirildi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün kategorisi getirilemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetProductVideosByProductId([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductVideoService/GetProductVideosByProductId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün videoları getirildi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün videoları getirilemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteProductVideoById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductVideoService/DeleteProductVideoById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün videosu silindi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün videosu silinemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteProductDocumentById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductDocumentService/DeleteProductDocumentById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün videosu silindi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün videosu silinemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetDocumentsByProductId([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductDocumentService/GetDocumentsByProductId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün videosu silindi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün videosu silinemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteProductOptionById([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductOptionService/DeleteProductOptionById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün opsiyonu silindi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürün opsiyonu silinemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetOptionsByProductId([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductOptionService/GetOptionsByProductId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürünün opsiyonları getirildi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürünün opsiyonları getirilemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetSelectedCategoryByProductId([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductCategoryService/GetSelectedCategoryByProductId";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürünün opsiyonları getirildi.", Response = apiResult.Response });
                }
                else
                {
                    return Json(new { Status = false, Message = apiResult.Message ?? "Ürünün opsiyonları getirilemedi.", Response = apiResult.Response });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteProductWithRelations([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var url = ServiceUrl + "ProductService/DeleteProductWithRelations";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                    return Json(new { Status = true, Message = "Ürün ve bağlantılı tüm bilgileri silindi.", Response = apiResult.Response });
                else
                    return Json(new { Status = false, Message = apiResult.Message ?? "Silme işlemi başarısız.", Response = apiResult.Response });
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message });
            }
        }



    }
}
