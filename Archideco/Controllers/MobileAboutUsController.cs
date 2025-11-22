using Archideco.ApiHelper;
using Archideco.DAL.Entities;
using Archideco.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace Archideco.Controllers
{
    public class MobileAboutUsController : BaseController
    {
        public MobileAboutUsController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            var aboutServiceUrl = ServiceUrl+"AboutUsService/GetAllAboutUs";
            var faqServiceUrl = ServiceUrl+"FaqService/GetAllFaqs";

            var parameters = new List<ServiceParameterObject>();

            Aboutus aboutus = null;
            List<Faq> faqs = new List<Faq>();

            var aboutResult = ApiResult.SendPostRequestFromBody(aboutServiceUrl, parameters);
            if (aboutResult.Status)
            {
                var aboutList = JsonConvert.DeserializeObject<List<Aboutus>>(aboutResult.Response);
                aboutus = aboutList.FirstOrDefault();
            }

            var faqResult = ApiResult.SendPostRequestFromBody(faqServiceUrl, parameters);
            if (faqResult.Status)
            {
                faqs = JsonConvert.DeserializeObject<List<Faq>>(faqResult.Response);
            }

            var viewModel = new AboutusWithFaqViewModel
            {
                Aboutus = aboutus,
                Faqs = faqs
            };

            return View(viewModel);
        }

    }
}
