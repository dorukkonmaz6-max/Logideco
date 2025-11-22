using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;       
using Microsoft.AspNetCore.Http;          
using Newtonsoft.Json;

namespace ADMINPanelArchideco.Controllers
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

        public string ServiceUrl { get; private set; } = "https://localhost:7231/";
        public string UserJson { get; private set; } = "";

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            try
            {

                var isLoggedIn = Request.Cookies.TryGetValue("cmsActiveUserId", out var uid)
                                 && !string.IsNullOrWhiteSpace(uid);

                var currentController = ControllerContext.ActionDescriptor.ControllerName;
                var currentAction = ControllerContext.ActionDescriptor.ActionName;

                if (!isLoggedIn)
                {
 
                    if (!string.Equals(currentController, "Login", StringComparison.OrdinalIgnoreCase))
                    {
                        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                        {
                            { "controller", "Login" },
                            { "action", "Index" }
                        });
                        return; 
                    }
                }
                else
                {
                    if (string.Equals(currentController, "Login", StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(currentAction, "Index", StringComparison.OrdinalIgnoreCase))
                    {
                        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                        {
                            { "controller", "Home" },
                            { "action", "Index" }
                        });
                        return; 
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during OnActionExecuting");

                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "controller", "Login" },
                    { "action", "Index" }
                });
                return; 
            }

            base.OnActionExecuting(filterContext);
        }

        private void RedirectUnauthenticatedUser(ActionExecutingContext filterContext)
        {

            var controllerName = ControllerContext.ActionDescriptor.ControllerName;

            if (!string.Equals(controllerName, "Login", StringComparison.OrdinalIgnoreCase))
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "controller", "Login" },
                    { "action", "Index" }
                });
              
            }
        }

        //private void RedirectAuthenticatedUser(ActionExecutingContext filterContext, string _token)
        //{
        //    // NOT: Token tabanlı akış örneği. Gerekirse yeniden uyarlanır.
        //    var _user = GetUserByToken(_token);
        //    if (_user != null)
        //    {
        //        var controllerName = ControllerContext.ActionDescriptor.ControllerName;
        //        if (string.Equals(controllerName, "Login", StringComparison.OrdinalIgnoreCase))
        //        {
        //            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
        //            {
        //                { "controller", "Home" },
        //                { "action", "Index" }
        //            });
        //        }
        //    }
        //    else
        //    {
        //        RemoveToken();
        //        RedirectUnauthenticatedUser(filterContext);
        //    }
        //}

        /// <summary>
        /// Cookie güvenli okuma; yoksa null döner.
        /// </summary>
        public string? GetCookie(string key)
        {
            return Request.Cookies.TryGetValue(key, out var val) ? val : null;
        }


        public void SetCookie(string key, string value, DateTime expires)
        {
            var option = new CookieOptions
            {
                Expires = expires,
                HttpOnly = true,
#if DEBUG
                Secure = false,            
#else
                Secure = true,              
#endif
                SameSite = SameSiteMode.Lax
            };

            Response.Cookies.Append(key, value, option);
        }

        public void RemoveCookie(string key)
        {
            Response.Cookies.Delete(key);
        }

        /// <summary>
        /// CMS için aktif kullanıcı id'sini (cmsActiveUserId) siler.
        /// </summary>
        public JsonResult RemoveToken()
        {
            try
            {
                Response.Cookies.Delete("cmsActiveUserId");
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

        /// <summary>
        /// View'ı string'e render eder. RenderAsync mutlaka beklenir (aksi halde boş dönebilir).
        /// </summary>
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

            viewResult.View.RenderAsync(viewContext).GetAwaiter().GetResult();
            return sw.ToString();
        }
    }
}
