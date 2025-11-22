using Archideco.ApiHelper;
using Archideco.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Archideco.DAL.Business;
using Archideco.Helper;

namespace Archideco.Controllers
{
    public class UserProfileController : BaseController
    {
        public UserProfileController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger)
            : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            var userIdStr = Request.Cookies["activeUserId"];
            if (string.IsNullOrEmpty(userIdStr))
            {
                return View(new UserProfileViewModel()); // boş model döndür
            }

            // Kullanıcı bilgilerini getir
            var userParameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_userid", userIdStr)
            };
            var userApiUrl = ServiceUrl + "SiteUserService/GetSiteUserById";
            var userApiResult = ApiResult.SendPostRequestFromBody(userApiUrl, userParameters);

            SiteUserViewModel user = null;
            if (userApiResult.Status && !string.IsNullOrEmpty(userApiResult.Response))
            {
                user = JsonConvert.DeserializeObject<SiteUserViewModel>(userApiResult.Response);
            }

            // Takip edilen şirketleri getir
            var companyParameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_userid", userIdStr)
            };
            var companyApiUrl = ServiceUrl + "UserCompanyFollowService/GetFollowedCompaniesWithJoin";
            var companyApiResult = ApiResult.SendPostRequestFromBody(companyApiUrl, companyParameters);

            List<CompanyDetailViewModel> followedCompanies = new List<CompanyDetailViewModel>();
            if (companyApiResult.Status && !string.IsNullOrEmpty(companyApiResult.Response))
            {
                followedCompanies = JsonConvert.DeserializeObject<List<CompanyDetailViewModel>>(companyApiResult.Response)
                                    ?? new List<CompanyDetailViewModel>();
            }

            var model = new UserProfileViewModel
            {
                User = user,
                FollowedCompanies = followedCompanies
            };

            return View(model);
        }

        [HttpPost]
        public JsonResult UpdateUserPassword([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });


                var oldPassword = _parameters.FirstOrDefault(x => string.Equals(x.Key, "_oldPassword", StringComparison.OrdinalIgnoreCase))?.Value;
                var newPassword = _parameters.FirstOrDefault(x => string.Equals(x.Key, "_newPassword", StringComparison.OrdinalIgnoreCase))?.Value;

                if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
                    return Json(new { Status = false, Code = 400, Message = "Eski ve yeni şifre boş olamaz." });

                var hashedOldPassword = MDFiveCreator.CreateHashedText(oldPassword);
                var hashedPassword = MDFiveCreator.CreateHashedText(newPassword);


                var serviceParams = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_oldPassword", hashedOldPassword),
                    new ServiceParameterObject("_id", userIdStr),
                    new ServiceParameterObject("_newPassword", hashedPassword)
                };

                var apiResult = ApiResult.SendPostRequestFromBody(ServiceUrl + "SiteUserService/UpdateUserPassword", serviceParams);

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateGeneralInfo([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                if (_parameters == null)
                    _parameters = new List<ServiceParameterObject>();

                _parameters.Add(new ServiceParameterObject("_id", userIdStr));

                var apiResult = ApiResult.SendPostRequestFromBody(ServiceUrl + "SiteUserService/UpdateSiteUserById", _parameters);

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
                // ASP.NET Core'da çerez değeri doğrudan string olarak alınır.
                var userIdStr = Request.Cookies["activeUserId"];

                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz firma ID." });

                // Kullanıcı ID'sinin geçerli bir sayı olup olmadığını kontrol etmek iyi bir pratiktir.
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

                // API'den gelen yanıt zaten JSON formatında olduğu için doğrudan döndürebilirsiniz.
                // Eğer ApiResult.SendPostRequestFromBody zaten bir nesne dönüyorsa, Json() sarmalayıcısına gerek kalmayabilir.
                // Ancak JsonResult döndürmek için bu doğru bir kullanımdır.
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        /// <summary>
        /// Kullanıcının tüm listelerini getirir (Cookie'den userId alır)
        /// </summary>
        [HttpPost]
        public JsonResult GetAllUserLists()
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userId", userIdStr)
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/GetAllUserLists",
                    parameters
                );

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }
        [HttpPost]
        public JsonResult RemoveProductFromUserList(int productId, string listName)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                if (productId <= 0 || string.IsNullOrWhiteSpace(listName))
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz parametreler." });

                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userId", userIdStr),
            new ServiceParameterObject("_productId", productId.ToString()),
            new ServiceParameterObject("_listName", listName)
        };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/RemoveProductFromUserList",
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
        public JsonResult CreateUserList(string listName)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // Liste adı kontrolü
                if (string.IsNullOrWhiteSpace(listName))
                    return Json(new { Status = false, Code = 400, Message = "Liste adı boş olamaz." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userId", userIdStr),
            new ServiceParameterObject("_listName", listName)
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/CreateUserList",
                    parameters
                );

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteUserList(string listName)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // Liste adı kontrolü
                if (string.IsNullOrWhiteSpace(listName))
                    return Json(new { Status = false, Code = 400, Message = "Liste adı boş olamaz." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userId", userIdStr),
            new ServiceParameterObject("_listName", listName)
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/DeleteUserList",
                    parameters
                );

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }
     
    }
}