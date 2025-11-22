using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json;

namespace Archideco.Controllers
{
   
        public class BaseController : Controller
        {
            private readonly ICompositeViewEngine _viewEngine;
            private readonly IWebHostEnvironment _env;
            private readonly ILogger<BaseController> _logger;

            public BaseController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger)
            {
                _viewEngine = viewEngine;
                _env = env;
                _logger = logger;
            }

            //public string ServiceUrl { get; private set; } = "https://oservice.referans.com/";
            public string ServiceUrl { get; private set; } = "https://localhost:7231/";
            public string UserJson { get; private set; } = "";

            public override void OnActionExecuting(ActionExecutingContext filterContext)
            {
                //try
                //{
                //    var cookie = GetCookie("token");
                //    if (cookie == null)
                //    {
                //        RedirectUnauthenticatedUser(filterContext);
                //    }
                //    else
                //    {
                //        //RedirectAuthenticatedUser(filterContext, cookie);
                //    }
                //}
                //catch (Exception ex)
                //{
                //    _logger.LogError(ex, "Error during OnActionExecuting");
                //}

                base.OnActionExecuting(filterContext);
            }

            private void RedirectUnauthenticatedUser(ActionExecutingContext filterContext)
            {
                var controllerName = filterContext.Controller.ToString()!.Replace("Website.CMS.Controllers.", "").Replace("Controller", "");
                if (controllerName != "Login")
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "controller", "Login" },
                    { "action", "Login" }
                });
                }
            }

            //private void RedirectAuthenticatedUser(ActionExecutingContext filterContext, string _token)
            //{
            //    var _user = GetUserByToken(_token);
            //    if (_user != null)
            //    {
            //        var controllerName = filterContext.Controller.ToString()!.Replace("Website.CMS.Controllers.", "").Replace("Controller", "");
            //        if (controllerName == "Login")
            //        {
            //            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
            //        {
            //            { "controller", "Home" },
            //            { "action", "Index" }
            //        });
            //        }
            //    }
            //    else
            //    {
            //        RemoveToken();
            //        RedirectUnauthenticatedUser(filterContext);
            //    }
            //}

            public string GetCookie(string key)
            {
                return Request.Cookies[key]!;
            }

            public void SetCookie(string key, string value, DateTime expires)
            {
                var option = new CookieOptions
                {
                    Expires = expires,
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };

                Response.Cookies.Append(key, value, option);
            }

            public void RemoveCookie(string key)
            {
                Response.Cookies.Delete(key);
            }

            public JsonResult RemoveToken()
            {
                try
                {
                    Response.Cookies.Delete("token");
                    return Json(true);
                }
                catch (Exception)
                {
                    return Json(false);
                }
            }

            //public User GetUserByToken(string _token)
            //{
            //    try
            //    {
            //        var url = $"{ServiceUrl}UserService/GetUserByToken";
            //        var paramList = new List<ServiceParameterObject>();
            //        paramList.Add(new ServiceParameterObject("_token", _token));
            //        var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            //        if (apiResult.Status)
            //        {
            //            return JsonConvert.DeserializeObject<User>(apiResult.Response!)!;
            //        }
            //        else
            //        {
            //            return null!;
            //        }
            //    }
            //    catch (System.Exception)
            //    {

            //        throw;
            //    }
            //}

            protected string RenderViewToString(string viewName, object model)
            {
                ViewData.Model = model;
                using var sw = new StringWriter();
                var viewResult = _viewEngine.FindView(ControllerContext, viewName, false);
                if (viewResult.View == null)
                {
                    throw new ArgumentNullException($"{viewName} does not match any available view");
                }

                var viewContext = new ViewContext(
                    ControllerContext,
                    viewResult.View,
                    ViewData,
                    TempData,
                    sw,
                    new HtmlHelperOptions()
                );
                viewResult.View.RenderAsync(viewContext);
                return sw.ToString();
            }
        }
    }

