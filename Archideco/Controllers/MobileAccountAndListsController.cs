using Archideco.ApiHelper;
using Archideco.DAL.Models;
using Archideco.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace Archideco.Controllers
{
    public class MobileAccountAndListsController : BaseController
    {
        public MobileAccountAndListsController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            var userIdStr = Request.Cookies["activeUserId"];
            if (string.IsNullOrEmpty(userIdStr))
            {
                return View(new UserProfileViewModel()); 
            }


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
                var userIdStr = Request.Cookies["activeUserId"];

                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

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
        public JsonResult GetAllUserLists()
        {
            try
            {
       
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

          
                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userId", userIdStr)
                };

       
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/GetAllUserLists",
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
           
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                if (string.IsNullOrWhiteSpace(listName))
                    return Json(new { Status = false, Code = 400, Message = "Liste adı boş olamaz." });


                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userId", userIdStr),
                    new ServiceParameterObject("_listName", listName)
                };


                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/CreateUserList",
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
        public JsonResult DeleteUserList(string listName)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });


                if (string.IsNullOrWhiteSpace(listName))
                    return Json(new { Status = false, Code = 400, Message = "Liste adı boş olamaz." });


                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userId", userIdStr),
                    new ServiceParameterObject("_listName", listName)
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/DeleteUserList",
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
        public JsonResult GetFollowedCompanies()
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userid", userIdStr)
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/GetFollowedCompaniesWithJoin",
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
        public JsonResult GetCompanyLogoUrl(int id)
        {
            try
            {
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                if (id <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz ID." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_id", id.ToString())
                };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "CompanyService/GetCompanyLogoByCompanyId",
                    parameters
                );

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }
    }
}
