using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class CMSUsersController : BaseController
    {
        public CMSUsersController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CMSUserAdd()
        {
            return View();
        }

        public IActionResult CMSUserEdit()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllCmsUser()
        {
            var url = ServiceUrl + "CmsUserService/GetAllCmsUsers/";
            var paramList = new List<ServiceParameterObject>();
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Herhangi bir CMS Kullanıcısı bulunamadı" });

        }
    }
}
