using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HomeServiceController : ControllerBase
    {
        HomePageBusiness homePageBusiness = HomePageBusiness.GetInstance();

        [HttpPost("GetHomePageViewModel")]
        public string GetHomePageViewModel(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var homePageViewModel = homePageBusiness.GetHomePage();

                if (homePageViewModel?.FirstSideProducts?.Any() == true)
                {
                    var firstProduct = homePageViewModel.FirstSideProducts.First();
                }


                var jsonSettings = new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    NullValueHandling = NullValueHandling.Ignore,
                    MaxDepth = 3 
                };

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 200,
                    Message = "OK",
                    Response = JsonConvert.SerializeObject(homePageViewModel, jsonSettings),
                    Status = true
                });
            }
            catch (Exception ex)
            {

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Şu anda ana sayfa yüklenemiyor. Lütfen daha sonra tekrar deneyiniz.",
                    Response = null,
                    Status = false
                });
            }
        }
    }
}