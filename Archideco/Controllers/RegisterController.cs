using Archideco.ApiHelper;
using Archideco.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Archideco.Controllers
{
    public class RegisterController : BaseController
    {
        public RegisterController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult UserRegister(string firstName, string lastName, string email, string phone, string password, bool acceptedUserAgreement, bool acceptedPrivacyPolicy)
        {
            try
            {
                var serviceUrl = ServiceUrl+"SiteUserService/AddSiteUser";

                var parameters = new List<ServiceParameterObject>();

                parameters.Add(new ServiceParameterObject("_firstname", firstName));
                parameters.Add(new ServiceParameterObject("_lastname", lastName));
                parameters.Add(new ServiceParameterObject("_email", email));
                parameters.Add(new ServiceParameterObject("_phone", phone));

                var hashedPassword = MDFiveCreator.CreateHashedText(password);
                parameters.Add(new ServiceParameterObject("_passwordHash", hashedPassword));

                parameters.Add(new ServiceParameterObject("_acceptedUserAgreement", acceptedUserAgreement.ToString()));
                parameters.Add(new ServiceParameterObject("_acceptedPrivacyPolicy", acceptedPrivacyPolicy.ToString()));

                var userResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);
                return Json(userResult);
            }
            catch (Exception exc)
            {
                return Json(new
                {
                    status = false,
                    code = 500,
                    message = "Kayıt işlemi sırasında bir hata oluştu. Lütfen tekrar deneyin.",
                    response = exc.Message
                });
            }
        }
    }
}
