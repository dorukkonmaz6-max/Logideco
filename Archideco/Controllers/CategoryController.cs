using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Archideco.Controllers
{
    public class CategoryController : BaseController
    {
   

        public CategoryController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            var serviceUrl = ServiceUrl+"ProductCategoryService/GetAllProductCategories";
            var parameters = new List<ServiceParameterObject>();

            var apiResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            if (apiResult != null && apiResult.Status && apiResult.Response != null)
            {
                var allCategories = JsonConvert.DeserializeObject<List<Category>>(apiResult.Response);
                var mainCategories = allCategories.Where(c => c.Maincategoryid == 0).ToList();

                var model = new CategoryDetailViewModel
                {
                    mainCategories = mainCategories,
                    subcategories = new List<Category>(),
                    products = new List<ProductViewModel>()
                };

                return View(model);
            }

            return View(new CategoryDetailViewModel
            {
                mainCategories = new List<Category>(),
                subcategories = new List<Category>(),
                products = new List<ProductViewModel>()
            });
        }

        [HttpPost]
        public JsonResult GetAllCategories()
        {
            try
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
            catch (Exception)
            {

                throw;
            }
        }
    }
}
