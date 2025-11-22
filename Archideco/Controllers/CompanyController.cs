using Archideco.ApiHelper;
using Archideco.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace Archideco.Controllers
{
    public class CompanyController : BaseController
    {
        public CompanyController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index(string countries = null, string cities = null)
        {
            var serviceUrl = ServiceUrl + "CompanyService/GetAllCompanies";
            var parameters = new List<ServiceParameterObject>();

            if (!string.IsNullOrEmpty(countries))
                parameters.Add(new ServiceParameterObject("countries", countries));

            if (!string.IsNullOrEmpty(cities))
                parameters.Add(new ServiceParameterObject("cities", cities));

            var apiResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            List<Archideco.DAL.Models.CompanyViewModel> allCompanies = new();
            List<Archideco.DAL.Models.CompanyViewModel> companies = new();

            if (apiResult != null && apiResult.Status && apiResult.Response != null)
            {
                allCompanies = JsonConvert.DeserializeObject<List<Archideco.DAL.Models.CompanyViewModel>>(apiResult.Response);
                companies = allCompanies;
            }

            ViewBag.AllCities = allCompanies
                .Where(c => !string.IsNullOrEmpty(c.CityName))
                .Select(c => c.CityName)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.AllCountries = allCompanies
                .Where(c => !string.IsNullOrEmpty(c.CountryName))
                .Select(c => c.CountryName)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            if (!string.IsNullOrEmpty(countries))
            {
                var selectedCountries = countries.Split(',').Select(x => x.Trim()).ToList();
                companies = companies.Where(c => selectedCountries.Contains(c.CountryName)).ToList();
            }

            if (!string.IsNullOrEmpty(cities))
            {
                var selectedCities = cities.Split(',').Select(x => x.Trim()).ToList();
                companies = companies.Where(c => selectedCities.Contains(c.CityName)).ToList();
            }

            ViewBag.SelectedCountries = !string.IsNullOrEmpty(countries)
                ? countries.Split(',').Select(x => x.Trim()).ToList()
                : new List<string>();

            ViewBag.SelectedCities = !string.IsNullOrEmpty(cities)
                ? cities.Split(',').Select(x => x.Trim()).ToList()
                : new List<string>();

            return View(companies);
        }

        public IActionResult FirmDetail(int id)
        {
            var serviceUrl = ServiceUrl + "CompanyService/GetCompanyById";

            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_id", id.ToString())
            };

            var result = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            if (result != null && result.Status && result.Response != null)
            {
                var companyDetail = JsonConvert.DeserializeObject<CompanyDetailViewModel>(result.Response);

                // Bu kısım doğru (ViewBag'e UserId'yi eklemek)
                var currentUserIdStr = Request.Cookies["activeUserId"] ?? "0";
                ViewBag.ActiveUserId = currentUserIdStr;

                return View(companyDetail);
            }

            return NotFound();
        }

        [HttpPost]
        public JsonResult FollowCompany(int companyId)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Lütfen giriş yapınız." });

                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz Company ID." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userid", userIdStr),
                    new ServiceParameterObject("_companyid", companyId.ToString())
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/AddFollow",
                    parameters
                );

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult CheckUserFollowingCompany(int companyId)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Lütfen Giriş Yapın." });

                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz şirket ID." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userid", userIdStr),
                    new ServiceParameterObject("_companyid", companyId.ToString())
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/IsUserFollowingCompany",
                    parameters
                );

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UnfollowCompany(int companyId)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Lütfen Giriş Yapın." });

                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz firma ID." });

                if (!int.TryParse(userIdStr, out int userId))
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz kullanıcı ID formatı." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userid", userId.ToString()),
                    new ServiceParameterObject("_companyid", companyId.ToString())
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/UnfollowUserCompany",
                    parameters
                );

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }



        [HttpPost]
        public JsonResult GetMessages(int companyId)
        {
            try
            {
       
                var senderUserIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(senderUserIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Mesaj Özelliğini Kullanmak İçin Lütfen Giriş Yapın." });

          
                int? receiverUserId = GetPrimaryUserIdForCompany(companyId);
                if (receiverUserId == null || receiverUserId == 0)
                {
                    return Json(new { Status = false, Code = 404, Message = "Mesajlaşılacak kullanıcı bulunamadı." });
                }

            
                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderId", senderUserIdStr),
                    new ServiceParameterObject("_receiverId", receiverUserId.Value.ToString())
                };

            
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "MessageService/GetMessagesBetweenUsers",
                    parameters
                );

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SendMessage(int receiverId, string content)
        {
            try
            {

                var senderUserIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(senderUserIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Mesaj Özelliğini Kullanmak İçin Lütfen Giriş Yapın." });
                    

                if (receiverId <= 0 || string.IsNullOrWhiteSpace(content))
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz parametreler." });


                int? receiverUserId = GetPrimaryUserIdForCompany(receiverId);
                if (receiverUserId == null || receiverUserId == 0)
                {
                    return Json(new { Status = false, Code = 404, Message = "Mesaj gönderilecek kullanıcı bulunamadı." });
                }


                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderid", senderUserIdStr),
                    new ServiceParameterObject("_receiverid", receiverUserId.Value.ToString()),
                    new ServiceParameterObject("_content", content)
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "MessageService/AddMessage", 
                    parameters
                );

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult MarkMessagesAsRead(int senderId)
        {
            try
            {

                var receiverUserIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(receiverUserIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Mesaj Özelliğini Kullanmak İçin Lütfen Giriş Yapın." });


                int? senderUserId = GetPrimaryUserIdForCompany(senderId);
                if (senderUserId == null || senderUserId == 0)
                {
                    return Json(new { Status = false, Code = 404, Message = "Kullanıcı bulunamadı." });
                }

   
                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderId", senderUserId.Value.ToString()),
                    new ServiceParameterObject("_receiverId", receiverUserIdStr)
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "MessageService/MarkMessagesAsRead", 
                    parameters
                );

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }


        private int? GetPrimaryUserIdForCompany(int companyId)
        {
            try
            {
                var userParams = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_companyId", companyId.ToString())
                };


                var userApiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "MessageService/GetUserIdWithCompanyId",
                    userParams
                );

                if (userApiResult.Status && !string.IsNullOrEmpty(userApiResult.Response))
                {

                    dynamic userObj = JsonConvert.DeserializeObject<dynamic>(userApiResult.Response);
                    if (userObj.Id != null)
                    {
                        int userId = (int)userObj.Id;
                        return userId > 0 ? userId : (int?)null;
                    }
                }
                return null;
            }
            catch (Exception)
            {

                return null;
            }
        }
    }
}