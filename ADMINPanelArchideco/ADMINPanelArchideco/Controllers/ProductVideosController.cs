using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using ADMINPanelArchideco.Controllers;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Archideco.ApiHelper;

public class ProductVideosController : BaseController
{
   

    public ProductVideosController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
    {
    }

    [HttpPost]
    public JsonResult AddVideo([FromBody] List<ServiceParameterObject> parameters)
    {
        try
        {
            var url = ServiceUrl + "ProductVideoService/AddProductVideo";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(new { Status = true, Message = "Ürün videosu başarıyla eklendi.", Response = apiResult.Response });
            }
            else
            {
                return Json(new { Status = false, Message = apiResult.Message ?? "Ürün videosu ekleme başarısız.", Response = apiResult.Response });
            }
        }
        catch (Exception ex)
        {
            return Json(new { Status = false, Message = "Hata: " + ex.Message });
        }
    }
}
