using Archideco.ApiHelper;
using Archideco.DAL.Models;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Archideco.Controllers;
using Microsoft.AspNetCore.Mvc.ViewEngines;

public class SearchController : BaseController
{
    public SearchController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
    {
    }


    public IActionResult Index(string query)
    {
        ViewBag.SearchText = query;
        return View();
    }

    public IActionResult SearchResultMobile(string query)
    {
        ViewBag.SearchText = query;
        return View();
    }




    [HttpPost]
    public JsonResult SearchAll([FromBody] List<ServiceParameterObject> parameters)
    {
        var url = ServiceUrl + "SearchService/SearchAll";
        var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

        if (apiResult.Status && !string.IsNullOrWhiteSpace(apiResult.Response))
        {
            return Json(new
            {
                Status = true,
                Data = apiResult.Response
            });
        }
        else
        {
            return Json(new
            {
                Status = false,
                Message = apiResult.Message ?? "Bilinmeyen bir hata oluştu."
            });
        }
    }
}
