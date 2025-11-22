using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Collections.Generic;

namespace ADMINPanelArchideco.Controllers
{
    public class SlideListController : BaseController
    {
        public SlideListController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult SlideEdit()
        {
            return View();
        }

        public IActionResult AddSlide()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllSlides()
        {
            var url = ServiceUrl + "HomeSliderService/GetAllHomesliders";
            var paramList = new List<ServiceParameterObject>();
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            return Json(apiResult);
        }

        [HttpPost]
        public JsonResult GetSlideById([FromBody] List<ServiceParameterObject> parameters)
        {
            var id = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;

            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", id),
            };

            var url = ServiceUrl + "HomeSliderService/GetHomesliderById";

            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "SSS bilgisi getirilemedi." });
            }
        }

        [HttpPost]
        public JsonResult AddSlide([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "HomeSliderService/AddHomeslider";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);
            return Json(apiResult);
        }

        [HttpPost]
        public JsonResult UpdateSlide([FromBody] List<ServiceParameterObject> parameters)
        {
            var url = ServiceUrl + "HomeSliderService/UpdateHomesliderById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);
            return Json(apiResult);
        }

        [HttpPost]
        public JsonResult DeleteSlide([FromBody] int id)
        {
            var url = ServiceUrl + "HomeSliderService/DeleteHomesliderById";

            var parameters = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", id.ToString())
            };

            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "Slide silme işlemi başarısız." });
            }
        }
        [HttpPost]
        public JsonResult UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Dosya seçilmedi." });
            }

            // wwwroot/uploads klasörü
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Benzersiz isim
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // Base URL (localhost / domain)
            var request = HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            var fileUrl = $"{baseUrl}/uploads/{uniqueFileName}";

            // Burada success + fileUrl dönüyoruz
            return Json(new { success = true, message = "Dosya başarıyla yüklendi.", fileName = fileUrl });
        }


    }
}
