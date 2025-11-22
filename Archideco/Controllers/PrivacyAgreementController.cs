using Archideco.DAL.Models;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc;
using Archideco.Controllers;
using Archideco.ApiHelper;

public class PrivacyAgreementController : BaseController
{
    private readonly ILogger<PrivacyAgreementController> _localLogger;

    public PrivacyAgreementController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger, ILogger<PrivacyAgreementController> localLogger)
        : base(env, viewEngine, logger)
    {
        _localLogger = localLogger;
    }

    public IActionResult Index()
    {
        var url = ServiceUrl + "PrivacyAgreementService/GetAllPrivacyAgreements";
        var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

        PrivacyAgreementViewModel model = new PrivacyAgreementViewModel();

        if (apiResult.Status && apiResult.Response != null)
        {
            try
            {
                var list = Newtonsoft.Json.JsonConvert.DeserializeObject<List<PrivacyAgreementViewModel>>(apiResult.Response.ToString());

                if (list != null && list.Count > 0)
                {
                    model = list[0];
                }
            }
            catch (Exception ex)
            {
                _localLogger.LogError($"Parse error: {ex.Message}");
            }
        }

        return View(model);
    }
}
