using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ADMINPanelArchideco.Controllers
{
    public class CompaniesController : BaseController
    {
        public CompaniesController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CompanyDetail()
        {
            return View();
        }
        
        public IActionResult CompanyProducts()
        {
            return View();
        }

        public IActionResult CompanyMenu()
        {
            return View();
        }

        public IActionResult AddCompany()
        {
            return View();
        }

        public IActionResult CompanyEdit()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllCompanies()
        {
            var paramlist = new List<ServiceParameterObject>();
            var url = ServiceUrl+"CompanyService/GetAllCompanies";

            var apiResult = ApiResult.SendPostRequestFromBody(url, paramlist);

            if (apiResult.Status)
                return Json(apiResult);
            else         
                return Json(new { Status = false, Message = "Hiç Firma Bulunamadı." });
        }

        [HttpPost]
        public JsonResult GetCompanyById([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "CompanyService/GetCompanyById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(new
                {
                    status = true,
                    message = "Firma başarıyla getirildi.",
                    response = apiResult.Response
                });
            }
            else
            {
                return Json(new
                {
                    status = false,
                    message = "Firma getirilirken hata oluştu."
                });
            }
        }

        [HttpPost]
        public JsonResult DeleteCompanyById([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "CompanyService/DeleteCompanyById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(new { status = true, message = "Firma başarıyla silindi." });
            }
            else
            {
                return Json(new { status = false, message = "Firma silinirken hata oluştu." });
            }
        }

        [HttpPost]
        public JsonResult UpdateCompany([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "CompanyService/UpdateCompanyById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(new { status = true, message = "Firma başarıyla güncellendi." });
            }
            else
            {
                return Json(new { status = false, message = "Firma güncellenirken hata oluştu." });
            }
        }

        [HttpPost]
        public JsonResult AddCompany([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "CompanyService/AddCompany";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(new { status = true, message = "Firma başarıyla eklendi." });
            }
            else
            {
                return Json(new { status = false, message = "Firma eklenirken hata oluştu." });
            }
        }

    }
}
