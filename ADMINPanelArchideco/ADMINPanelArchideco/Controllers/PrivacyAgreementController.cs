using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class PrivacyAgreementController : BaseController
    {
        public PrivacyAgreementController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetAllPrivacyAgreements()
        {
            var url = ServiceUrl + "PrivacyAgreementService/GetAllPrivacyAgreements";
            var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

            // Servis ApiResult.Response içinde string JSON döndürüyor → onu direkt dönüyoruz
            if (apiResult.Status)
                return Json(apiResult.Response);

            return Json(new { Status = false, Message = "Herhangi bir gizlilik sözleşmesi bulunamadı." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // AutoValidate varsa eklenmesi gerekmeyebilir
        public JsonResult UpdatePrivacyAgreement(int id, string title, string text)
        {
            var paramList = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_id", id.ToString()),
                new ServiceParameterObject("_title", title ?? string.Empty),
                new ServiceParameterObject("_text", text ?? string.Empty)
            };

            var url = ServiceUrl + "PrivacyAgreementService/UpdatePrivacyAgreement";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            // Servisin döndürdüğü ApiResult’ı aynen yansıtmak debug açısından daha uygundur
            return Json(apiResult);
        }

    }

}
