using Archideco.ApiHelper;
using Archideco.DAL.Entities;
using Archideco.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace Archideco.Controllers
{
    public class LoginController : BaseController
    {
        public LoginController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }  

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Logout()
        {

            RemoveCookie("activeUserId");
            RemoveCookie("currentCompanyId");

            return RedirectToAction("Index", "Login");
        }

        public void RemoveCookie(string key)
        {
            if (Request.Cookies[key] != null)
            {
                Response.Cookies.Delete(key);
            }
        }

        [HttpPost]
        public JsonResult GetCurrentUserInfo()
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrEmpty(userIdStr))
                    return Json(new { status = false, message = "Kullanıcı giriş yapmamış." });

                int userId = int.Parse(userIdStr);

                var serviceUrl = ServiceUrl + "SiteUserService/GetSiteUserById";
                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_id", userId.ToString())
                };
                var userResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

                if (userResult.Status)
                {
                    var systemUser = JsonConvert.DeserializeObject<User>(userResult.Response);
                    return Json(new { status = true, user = systemUser });
                }
                else
                {
                    return Json(new { status = false, message = "Kullanıcı bulunamadı." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Bir hata oluştu.", detail = ex.Message });
            }
        }



        public JsonResult UserLogin(string _userName, string _password)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(_userName) || string.IsNullOrWhiteSpace(_password))
                {
                    return Json(new { status = false, message = "E-posta ve şifre alanları boş bırakılamaz." });
                }


                var hashedPassword = MDFiveCreator.CreateHashedText(_password.Trim());

                var serviceUrl = ServiceUrl+"SiteUserService/GetUserByUsernameAndPassword";

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userName", _userName.Trim()),
                    new ServiceParameterObject("_password", hashedPassword)
                };

                var userResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);
                if(userResult.Status)
                {
                    var systemUser = JsonConvert.DeserializeObject<User>(userResult.Response);
                    SetCookie("activeUserId",systemUser.Id.ToString(),DateTime.Now.AddDays(30));
                    SetCookie("currentCompanyId", systemUser.CompanyId.ToString(), DateTime.Now.AddDays(30));

                }
                return Json(userResult);
            }
            catch (Exception exc)
            {
                return Json(new
                {
                    status = false,
                    message = "Şu anda bu işlemi gerçekleştiremiyoruz.",
                    response = exc.Message
                });
            }
        }

        public string GetCookie(string key)
        {
            return Request.Cookies[key]!;
        }

        public void SetCookie(string key, string value, DateTime expires)
        {
            var option = new CookieOptions
            {
                Expires = expires,
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            };

            Response.Cookies.Append(key, value, option);
        }
    }
}
