using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using ADMINPanelArchideco.Controllers;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Archideco.ApiHelper;

public class ProductOptionsController : BaseController
{
   

    public ProductOptionsController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
    {
    }


    [HttpPost]
    public JsonResult GetAllOptionGroups()
    {
        var url = ServiceUrl + "OptionGroupService/GetAllOptiongroups";

        var paramList = new List<ServiceParameterObject>(); 

        var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

        if (apiResult.Status)
            return Json(new { status = true, response = apiResult.Response });
        else
            return Json(new { status = false, message = apiResult.Message });
    }

    [HttpPost]
    public JsonResult GetAllOptions()
    {
        var url = ServiceUrl + "OptionService/GetAllOptions";

        var paramList = new List<ServiceParameterObject>();

        var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

        if (apiResult.Status)
            return Json(new { status = true, response = apiResult.Response });
        else
            return Json(new { status = false, message = apiResult.Message });
    }

    [HttpPost]
    public JsonResult AddProductOption([FromBody] List<ServiceParameterObject> parameters)
    {
        try
        {
            var url = ServiceUrl + "ProductOptionService/AddProductOption";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(new
                {
                    status = true,
                    message = apiResult.Message,
                    data = apiResult.Response
                });
            }
            else
            {
                return Json(new
                {
                    status = false,
                    message = apiResult.Message ?? "Ürün opsiyonu eklenirken hata oluştu."
                });
            }
        }
        catch (Exception ex)
        {
            return Json(new
            {
                status = false,
                message = "Sunucu hatası: " + ex.Message
            });
        }
    }

}
