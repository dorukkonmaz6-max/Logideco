using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class UsersController : BaseController
    {


        public UsersController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult UserDetail(int id)
        {
            ViewBag.UserId = id;
            return View();
        }

        [HttpPost]
        public JsonResult GetAllUser()
        {
            var paramList = new List<ServiceParameterObject>();
            var url = ServiceUrl + "SiteUserService/GetAllSiteUsers";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Herhangi bir kullanıcı bilgisi bulunamadı." });
        }

        [HttpPost]
        public JsonResult DeleteSiteUserById([FromBody] List<ServiceParameterObject> paramList)
        {
            var url = ServiceUrl + "SiteUserService/DeleteSiteUserById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "Silme işlemi başarısız." });
            }
        }

        [HttpPost]
        public JsonResult GetUserById([FromBody] List<ServiceParameterObject> paramList)
        {
            var url = ServiceUrl + "SiteUserService/GetSiteUserById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "Kullanıcı bilgisi bulunamadı." });
            }
        }

        [HttpPost]
        public JsonResult GetFollowedCompaniesByUserId([FromBody] List<ServiceParameterObject> paramList)
        {
            var url = ServiceUrl + "UserCompanyFollowService/GetFollowedCompaniesByUserId";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "Takip edilen firma bulunamadı." });
            }
        }

    }
}
