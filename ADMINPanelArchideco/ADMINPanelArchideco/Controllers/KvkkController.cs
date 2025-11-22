using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Archideco.ApiHelper;

namespace ADMINPanelArchideco.Controllers
{
    // Eğer Area kullanıyorsanız:
    // [Area("Admin")]
    public class KvkkController : BaseController
    {
        public KvkkController(
            IWebHostEnvironment env,
            ICompositeViewEngine viewEngine,
            ILogger<BaseController> logger
        ) : base(env, viewEngine, logger) { }

        public IActionResult Index() => View();

        // --- GET ALL PROXY ---
        [HttpPost]
        public JsonResult GetAllKvkk()
        {
            var url = ServiceUrl + "KvkkService/GetAllKvkk";
            var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

            // Servis ApiResult.Response içinde string JSON döndürüyor → onu direkt dönüyoruz
            if (apiResult.Status)
                return Json(apiResult.Response);

            return Json(new { Status = false, Message = "Herhangi bir KVKK metni bulunamadı." });
        }

        // --- UPDATE PROXY ---
        [HttpPost]
        [ValidateAntiForgeryToken] // Global AutoValidate varsa zaten gerekiyor
        public JsonResult UpdateKvkkById(int id, string title, string text)
        {
            var paramList = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_id",    id.ToString()),
                new ServiceParameterObject("_title", title ?? string.Empty),
                new ServiceParameterObject("_text",  text  ?? string.Empty),
            };

            var url = ServiceUrl + "KvkkService/UpdateKvkkById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            // Servisin döndürdüğü ApiResult'ı aynen yansıtmak daha rahat debug edilir
            return Json(apiResult);
        }
    }
}
