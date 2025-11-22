using Archideco.ApiHelper;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace Archideco.Controllers
{
    public class KvkkController1 : BaseController
    {
        public KvkkController1(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            var url = ServiceUrl + "KvkkService/GetAllKvkk";
            var parameters = new List<ServiceParameterObject>();

            KvkkViewModel kvkk = null;

            try
            {
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);
                if (apiResult != null && apiResult.Status && !string.IsNullOrEmpty(apiResult.Response))
                {
                    var list = JsonConvert.DeserializeObject<List<Kvkk>>(apiResult.Response);
                    var entity = list.FirstOrDefault();
                    if (entity != null)
                    {
                        kvkk = new KvkkViewModel
                        {
                            Id = entity.Id,
                            Title = entity.Title,
                            Text = entity.Text
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("KVKK yüklenirken hata: " + ex.Message);
            }

            return View(kvkk);
        }
    }
        
    }


