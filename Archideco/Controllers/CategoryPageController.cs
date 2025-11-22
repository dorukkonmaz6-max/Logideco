using Archideco.ApiHelper;
using Archideco.Controllers;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

public class CategoryPageController : BaseController
{
    public CategoryPageController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
    {
    }

    public IActionResult Index(int id)
    {
        var serviceUrl = ServiceUrl+"ProductCategoryService/GetCategoryDetail";

        var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_categoryId", id.ToString())
        };

        var apiResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

        if (apiResult != null && apiResult.Status && apiResult.Response != null)
        {
            var categoryDetail = JsonConvert.DeserializeObject<CategoryDetailViewModel>(apiResult.Response);
            return View(categoryDetail);
        }

        return View(new CategoryDetailViewModel
        {
            mainCategories = new List<Category>(),
            subcategories = new List<Category>(),
            products = new List<ProductViewModel>()
        });
    }
}
