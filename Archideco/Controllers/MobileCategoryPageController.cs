using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Archideco.DAL.Models;
using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc.ViewEngines;


namespace Archideco.Controllers
{
    public class MobileCategoryPageController : BaseController
    {
 

        public MobileCategoryPageController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger)
            : base(env, viewEngine, logger)
        {

        }

        public IActionResult Index(int id, string companies = null, string options = null)
        {
            var url = ServiceUrl + "ProductCategoryService/GetCategoryDetail";

            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_categoryId", id.ToString())
            };

            if (!string.IsNullOrEmpty(companies))
                parameters.Add(new ServiceParameterObject("_companies", companies));

            if (!string.IsNullOrEmpty(options))
                parameters.Add(new ServiceParameterObject("_options", options));

            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult != null && apiResult.Status)
            {
                var categoryDetail = JsonConvert.DeserializeObject<CategoryDetailViewModel>(apiResult.Response);

                var selectedCompaniesIds = !string.IsNullOrEmpty(companies)
                    ? companies.Split(',').Select(int.Parse).ToList()
                    : new List<int>();

                var selectedOptionIds = !string.IsNullOrEmpty(options)
                    ? options.Split(',').Select(int.Parse).ToList()
                    : new List<int>();

                ViewData["SelectedCompanies"] = selectedCompaniesIds;
                ViewData["SelectedOptions"] = selectedOptionIds;

                return View("Index", categoryDetail);
            }

            ViewData["SelectedCompanies"] = new List<int>();
            ViewData["SelectedOptions"] = new List<int>();
            return View("Index", new CategoryDetailViewModel());
        }


        [HttpGet]
        public JsonResult GetOptionsByGroupId(int groupId)
        {
            try
            {
                var options = new DAL.Business.OptionBusiness().GetOptionsByGroupId(groupId);

                if (options == null || !options.Any())
                    return Json(new List<object>());

                var result = options.Select(x => new
                {
                    x.Id,
                    x.Name
                }).ToList();

                return Json(result);
            }
            catch
            {
                return Json(new List<object>());
            }
        }

        public IActionResult MainCategoryProducts(int id, string companies = null, string options = null)
        {
            var paramList = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_mainCategoryId", id.ToString()),
                new ServiceParameterObject("_selectedCompanyIds", companies ?? string.Empty),
                new ServiceParameterObject("_selectedOptionIds", options ?? string.Empty)
            };

            var url = ServiceUrl + "ProductCategoryService/GetMainCategoryWithAllProducts";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status && apiResult.Response != null)
            {
                var model = JsonConvert.DeserializeObject<CategoryDetailViewModel>(apiResult.Response.ToString());

                ViewData["SelectedCompanies"] = string.IsNullOrEmpty(companies) ? new List<int>() : companies.Split(',').Select(int.Parse).ToList();
                ViewData["SelectedOptions"] = string.IsNullOrEmpty(options) ? new List<int>() : options.Split(',').Select(int.Parse).ToList();

                return View("MainCategoryProducts", model);
            }
            else
            {
                // Hata durumu
                return View("MainCategoryProducts", new CategoryDetailViewModel());
            }
        }

    }
}
