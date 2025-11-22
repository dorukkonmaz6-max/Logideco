using Archideco.ApiHelper;
using Archideco.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.Controllers
{
    public class MobileFirmsController : BaseController
    {
        public MobileFirmsController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }
        public IActionResult Index(string countries = null, string cities = null)
        {
            var serviceUrl = ServiceUrl + "CompanyService/GetAllCompanies";
            var parameters = new List<ServiceParameterObject>();
            var apiResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            List<Archideco.DAL.Models.CompanyViewModel> allCompanies = new();
            List<Archideco.DAL.Models.CompanyViewModel> companies = new();

            if (apiResult != null && apiResult.Status && !string.IsNullOrEmpty(apiResult.Response))
            {
                allCompanies = JsonConvert.DeserializeObject<List<Archideco.DAL.Models.CompanyViewModel>>(apiResult.Response);
                companies = allCompanies;
            }

            if (!string.IsNullOrEmpty(countries))
            {
                var selectedCountries = countries.Split(',').Select(x => x.Trim()).ToList();
                companies = companies.Where(c => !string.IsNullOrEmpty(c.CountryName) && selectedCountries.Contains(c.CountryName)).ToList();
            }

            if (!string.IsNullOrEmpty(cities))
            {
                var selectedCities = cities.Split(',').Select(x => x.Trim()).ToList();
                companies = companies.Where(c => !string.IsNullOrEmpty(c.CityName) && selectedCities.Contains(c.CityName)).ToList();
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

            ViewBag.SelectedCountries = !string.IsNullOrEmpty(countries)
                ? countries.Split(',').Select(x => x.Trim()).ToList()
                : new List<string>();

            ViewBag.SelectedCities = !string.IsNullOrEmpty(cities)
                ? cities.Split(',').Select(x => x.Trim()).ToList()
                : new List<string>();

            return View(companies);
        }
        public IActionResult MobileFirmDetail(int id)
        {

            var userIdStr = Request.Cookies["activeUserId"];
            if (!string.IsNullOrEmpty(userIdStr) && int.TryParse(userIdStr, out int userId))
            {
                ViewBag.ActiveUserId = userId;
            }
            else
            {
                ViewBag.ActiveUserId = 0;
            }

            var serviceUrl = ServiceUrl + "CompanyService/GetCompanyById";

            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_id", id.ToString())
            };

            var apiResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            if (apiResult != null && apiResult.Status && !string.IsNullOrEmpty(apiResult.Response))
            {
                var companyDetail = JsonConvert.DeserializeObject<CompanyDetailViewModel>(apiResult.Response);
                return View(companyDetail);
            }

            return NotFound();
        }

        public IActionResult MobileFirmDetailMenu(int id)
        {
            var userIdStr = Request.Cookies["activeUserId"];
            if (!string.IsNullOrEmpty(userIdStr) && int.TryParse(userIdStr, out int userId))
            {
                ViewBag.ActiveUserId = userId;
            }
            else
            {
                ViewBag.ActiveUserId = 0; 
            }

            
            var serviceUrl = ServiceUrl + "CompanyService/GetCompanyById";

            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_id", id.ToString())
            };

            var apiResult = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);

            if (apiResult != null && apiResult.Status && !string.IsNullOrEmpty(apiResult.Response))
            {
                var companyDetail = JsonConvert.DeserializeObject<CompanyDetailViewModel>(apiResult.Response);
                return View(companyDetail);
            }

            return NotFound();
        }

        [HttpPost]
        public JsonResult FollowCompany(int companyId)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // CompanyId kontrolü
                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz şirket ID." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userid", userIdStr),
                    new ServiceParameterObject("_companyid", companyId.ToString())
                };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/AddFollow",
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
        public JsonResult CheckUserFollowingCompany(int companyId)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // CompanyId kontrolü
                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz şirket ID." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userid", userIdStr),
            new ServiceParameterObject("_companyid", companyId.ToString())
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/IsUserFollowingCompany",
                    parameters
                );

                // Debug için log
                Console.WriteLine($"Check Follow API Result: {JsonConvert.SerializeObject(apiResult)}");

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Check Follow Error: {ex.Message}");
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

    }
}
