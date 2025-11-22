using System;
using System.Collections.Generic;
using System.Linq;
using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class PackageProductsController : BaseController
    {
        public PackageProductsController(
            IWebHostEnvironment env,
            ICompositeViewEngine viewEngine,
            ILogger<BaseController> logger
        ) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetAllPackages()
        {
            try
            {
                var url = (ServiceUrl ?? "").TrimEnd('/') + "/ProductPackageService/GetAllPackages";
                var parameters = new List<ServiceParameterObject>();
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult != null && apiResult.Status)
                {
                    return Json(apiResult);
                }
                else
                {
                    var msg = apiResult?.Message ?? "Paketler listelenemedi.";
                    return Json(new { Status = false, Message = msg, Response = "" });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message, Response = "" });
            }
        }
        [HttpPost]
        public JsonResult GetPackageProductRelations([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var packageIdStr = parameters?.FirstOrDefault(p => p.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return Json(new { Status = false, Message = "Paket ID gereklidir (_packageId).", Response = "" });
                }

                var url = (ServiceUrl ?? "").TrimEnd('/') + "/ProductPackageService/GetPackageProductRelations";

                var paramList = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_packageId", packageIdStr)
        };

                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult != null && apiResult.Status)
                {
                    return Json(apiResult);
                }
                else
                {
                    var msg = apiResult?.Message ?? "Paket ilişkileri getirilemedi.";
                    return Json(new { Status = false, Message = msg, Response = "" });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message, Response = "" });
            }
        }

        [HttpPost]
        public JsonResult UpdatePackage([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var packageIdStr = parameters?.FirstOrDefault(p => p.Key == "_packageId")?.Value;
                var packageName = parameters?.FirstOrDefault(p => p.Key == "_packageName")?.Value;
                var description = parameters?.FirstOrDefault(p => p.Key == "_description")?.Value;
                var buttonText = parameters?.FirstOrDefault(p => p.Key == "_buttonText")?.Value;
                var buttonUrl = parameters?.FirstOrDefault(p => p.Key == "_buttonUrl")?.Value;
                var displayOrderStr = parameters?.FirstOrDefault(p => p.Key == "_displayOrder")?.Value;
                var isActiveStr = parameters?.FirstOrDefault(p => p.Key == "_isActive")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return Json(new { Status = false, Message = "Paket ID gereklidir (_packageId).", Response = "" });
                }

                if (!int.TryParse(packageIdStr, out var packageId) || packageId <= 0)
                    return Json(new { Status = false, Message = "Geçersiz paket ID.", Response = "" });

                var url = (ServiceUrl ?? "").TrimEnd('/') + "/ProductPackageService/UpdatePackage";

                var body = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_packageId", packageId.ToString()),
            new ServiceParameterObject("_packageName", packageName ?? ""),
            new ServiceParameterObject("_description", description ?? ""),
            new ServiceParameterObject("_buttonText", buttonText ?? ""),
            new ServiceParameterObject("_buttonUrl", buttonUrl ?? ""),
            new ServiceParameterObject("_displayOrder", displayOrderStr ?? "0"),
            new ServiceParameterObject("_isActive", isActiveStr ?? "true")
        };

                var apiResult = ApiResult.SendPostRequestFromBody(url, body);

                if (apiResult != null && apiResult.Status)
                    return Json(apiResult);

                var msg = apiResult?.Message ?? "Paket güncellenemedi.";
                return Json(new { Status = false, Message = msg, Response = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message, Response = "" });
            }
        }

        [HttpPost]
        public JsonResult DeletePackage([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var packageIdStr = parameters?.FirstOrDefault(p => p.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return Json(new { Status = false, Message = "Paket ID gereklidir (_packageId).", Response = "" });
                }

                if (!int.TryParse(packageIdStr, out var packageId) || packageId <= 0)
                    return Json(new { Status = false, Message = "Geçersiz paket ID.", Response = "" });

                var url = (ServiceUrl ?? "").TrimEnd('/') + "/ProductPackageService/DeletePackage";

                var body = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_packageId", packageId.ToString())
        };

                var apiResult = ApiResult.SendPostRequestFromBody(url, body);

                if (apiResult != null && apiResult.Status)
                    return Json(apiResult);

                var msg = apiResult?.Message ?? "Paket silinemedi.";
                return Json(new { Status = false, Message = msg, Response = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message, Response = "" });
            }
        }
        [HttpPost]
        public JsonResult CreatePackage([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var packageName = parameters?.FirstOrDefault(p => p.Key == "_packageName")?.Value;
                var description = parameters?.FirstOrDefault(p => p.Key == "_description")?.Value;
                var buttonText = parameters?.FirstOrDefault(p => p.Key == "_buttonText")?.Value;
                var buttonUrl = parameters?.FirstOrDefault(p => p.Key == "_buttonUrl")?.Value;
                var displayOrderStr = parameters?.FirstOrDefault(p => p.Key == "_displayOrder")?.Value;
                var isActiveStr = parameters?.FirstOrDefault(p => p.Key == "_isActive")?.Value;

                if (string.IsNullOrWhiteSpace(packageName))
                {
                    return Json(new { Status = false, Message = "Paket adı gereklidir (_packageName).", Response = "" });
                }

                var url = (ServiceUrl ?? "").TrimEnd('/') + "/ProductPackageService/CreatePackage";

                var body = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_packageName", packageName ?? ""),
            new ServiceParameterObject("_description", description ?? ""),
            new ServiceParameterObject("_buttonText", buttonText ?? ""),
            new ServiceParameterObject("_buttonUrl", buttonUrl ?? ""),
            new ServiceParameterObject("_displayOrder", displayOrderStr ?? "0"),
            new ServiceParameterObject("_isActive", isActiveStr ?? "true")
        };

                var apiResult = ApiResult.SendPostRequestFromBody(url, body);

                if (apiResult != null && apiResult.Status)
                    return Json(apiResult);

                var msg = apiResult?.Message ?? "Paket oluşturulamadı.";
                return Json(new { Status = false, Message = msg, Response = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message, Response = "" });
            }

        }
        [HttpPost]
        public JsonResult GetAllActiveProductsWithImages()
        {
            try
            {
                var url = ServiceUrl + "ProductService/GetAllActiveProductsWithImages";
                var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

                if (apiResult.Status)
                {
                    // apiResult.Response zaten deserialize edilmiş obje
                    return Json(apiResult.Response);
                }

                return Json(new { Status = false, Message = "Aktif ürün bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata oluştu: " + ex.Message });
            }

        }
      
        [HttpPost]
        public JsonResult AddProductToPackage([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var packageIdStr = parameters?.FirstOrDefault(p => p.Key == "_packageId")?.Value;
                var productIdStr = parameters?.FirstOrDefault(p => p.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr) || string.IsNullOrWhiteSpace(productIdStr))
                {
                    return Json(new { Status = false, Message = "Paket ID ve Ürün ID gereklidir.", Response = "" });
                }

                if (!int.TryParse(packageIdStr, out var packageId) || packageId <= 0)
                    return Json(new { Status = false, Message = "Geçersiz paket ID.", Response = "" });

                if (!int.TryParse(productIdStr, out var productId) || productId <= 0)
                    return Json(new { Status = false, Message = "Geçersiz ürün ID.", Response = "" });

                var url = (ServiceUrl ?? "").TrimEnd('/') + "/ProductPackageService/AddProductToPackage";

                var body = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_packageId", packageId.ToString()),
            new ServiceParameterObject("_productId", productId.ToString())
        };

                var apiResult = ApiResult.SendPostRequestFromBody(url, body);

                if (apiResult != null && apiResult.Status)
                    return Json(apiResult);

                var msg = apiResult?.Message ?? "Ürün pakete eklenemedi.";
                return Json(new { Status = false, Message = msg, Response = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message, Response = "" });
            }
        }
        [HttpPost]
        public JsonResult RemoveProductFromPackage([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var packageIdStr = parameters?.FirstOrDefault(p => p.Key == "_packageId")?.Value;
                var productIdStr = parameters?.FirstOrDefault(p => p.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr) || string.IsNullOrWhiteSpace(productIdStr))
                {
                    return Json(new { Status = false, Message = "Paket ID ve Ürün ID gereklidir.", Response = "" });
                }

                if (!int.TryParse(packageIdStr, out var packageId) || packageId <= 0)
                    return Json(new { Status = false, Message = "Geçersiz paket ID.", Response = "" });

                if (!int.TryParse(productIdStr, out var productId) || productId <= 0)
                    return Json(new { Status = false, Message = "Geçersiz ürün ID.", Response = "" });

                var url = (ServiceUrl ?? "").TrimEnd('/') + "/ProductPackageService/RemoveProductFromPackage";
                var body = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_packageId", packageId.ToString()),
            new ServiceParameterObject("_productId", productId.ToString())
        };

                var apiResult = ApiResult.SendPostRequestFromBody(url, body);

                if (apiResult != null && apiResult.Status)
                    return Json(apiResult);

                var msg = apiResult?.Message ?? "Ürün paketten kaldırılamadı.";
                return Json(new { Status = false, Message = msg, Response = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata: " + ex.Message, Response = "" });
            }
        }

    }

}
