using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Archideco.Models;
using Archideco.ApiHelper;
using Archideco.DAL.Business;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Archideco.Controllers
{
    public class ProductPackageController : BaseController
    {
        public ProductPackageController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index(int id)
        {
            var url = ServiceUrl + "ProductPackageService/GetPackageDetailWithProductsViewModel";
            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_packageId", id.ToString())
            };

            ProductPackagesViewModel packageViewModel = null;

            try
            {
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult != null && apiResult.Status && !string.IsNullOrEmpty(apiResult.Response))
                {
                    packageViewModel = JsonConvert.DeserializeObject<ProductPackagesViewModel>(apiResult.Response);
                }
                else
                {
                    ViewBag.ErrorMessage = apiResult?.Message ?? "Paket detayları yüklenemedi.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Paket detayları yüklenirken hata: " + ex.Message);
                ViewBag.ErrorMessage = "Paket detayları yüklenirken bir hata oluştu.";
            }

            return View(packageViewModel);
        }
    }
}