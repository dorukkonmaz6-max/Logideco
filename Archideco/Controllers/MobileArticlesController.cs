using Archideco.ApiHelper;
using Archideco.DAL.Entities;
using Archideco.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Archideco.Controllers
{
    public class MobileArticlesController : BaseController
    {
        public MobileArticlesController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            var serviceUrl = ServiceUrl + "ArticleService/GetAllArticles";

            var parameters = new List<ServiceParameterObject>();
            var articles = new List<Article>();

            var result = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);
            if (result != null && result.Status)
            {
                articles = JsonConvert.DeserializeObject<List<Article>>(result.Response);
            }

            return View(articles);
        }

        public IActionResult MobileArticlesDetail(int id)
        {
            var serviceUrl = ServiceUrl + "ArticleService/GetArticleById";

            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_id", id.ToString())
            };

            var result = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);
            if (result == null || !result.Status || string.IsNullOrEmpty(result.Response))
                return NotFound();

            ArticleDetailViewModel viewModel = null;

            try
            {
                viewModel = JsonConvert.DeserializeObject<ArticleDetailViewModel>(result.Response);
            }
            catch (JsonException)
            {

                var responseObject = JsonConvert.DeserializeObject<dynamic>(result.Response);
                if (responseObject?.response != null)
                {
                    viewModel = JsonConvert.DeserializeObject<ArticleDetailViewModel>(responseObject.response.ToString());
                }
            }

            if (viewModel?.Article == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
        public IActionResult ArticleDetail(int id)
        {
            var serviceUrl = ServiceUrl + "ArticleService/GetArticleById";

            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_id", id.ToString())
            };

            var viewModel = new ArticleDetailViewModel();

            var result = ApiResult.SendPostRequestFromBody(serviceUrl, parameters);
            if (result != null && result.Status)
            {
                viewModel = JsonConvert.DeserializeObject<ArticleDetailViewModel>(result.Response);
            }

            return View(viewModel);
        }


        [HttpPost]
        public JsonResult GetAllArticles()
        {
            var paramList = new List<ServiceParameterObject>();
            var url = ServiceUrl + "ArticleService/GetAllArticles";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Hiç makale bulunamadı." });
        }


    }
}
