using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Archideco.DAL.Models;
using Archideco.ApiHelper;
using Archideco.DAL.Business;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Archideco.Controllers
{
    public class ProductListController : BaseController
    {
        public ProductListController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index(int id, string companies = null, string options = null)
        {
            var serviceUrl = ServiceUrl + "ProductCategoryService/GetCategoryDetail";

            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_categoryId", id.ToString())
            };

            if (!string.IsNullOrEmpty(companies))
            {
                parameters.Add(new ServiceParameterObject("_companies", companies));
            }

            if (!string.IsNullOrEmpty(options))
            {
                parameters.Add(new ServiceParameterObject("_options", options));
            }

            var apiResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            if (apiResult != null && apiResult.Status)
            {
                var categoryDetail = JsonConvert.DeserializeObject<CategoryDetailViewModel>(apiResult.Response);

                var selectedCompaniesIds = new List<int>();
                if (!string.IsNullOrEmpty(companies))
                    selectedCompaniesIds = companies.Split(',').Select(int.Parse).ToList();

                var selectedOptionIds = new List<int>();
                if (!string.IsNullOrEmpty(options))
                    selectedOptionIds = options.Split(',').Select(int.Parse).ToList();

                ViewData["SelectedCompanies"] = selectedCompaniesIds;
                ViewData["SelectedOptions"] = selectedOptionIds;

                return View(categoryDetail);
            }

            ViewData["SelectedCompanies"] = new List<int>();
            ViewData["SelectedOptions"] = new List<int>();
            return View(new CategoryDetailViewModel());
        }

        [HttpGet]
        public JsonResult GetOptionsByGroupId(int groupId)
        {
            try
            {
                var options = new OptionBusiness().GetOptionsByGroupId(groupId);

                if (options == null || !options.Any())
                {
                    return Json(new List<object>());
                }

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
    }
}
