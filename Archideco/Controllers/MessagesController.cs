using Archideco.ApiHelper;
using Archideco.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;


namespace Archideco.Controllers
{
    public class MessagesController : BaseController
    {

        public MessagesController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {

            var currentUserId = GetCookie("activeUserId");
            if (string.IsNullOrEmpty(currentUserId))
            {

                return RedirectToAction("Index", "Login");
            }

            return View();
        }


        [HttpPost]
        public JsonResult GetMessages()
        {
            try
            {

                var currentUserId = GetCookie("activeUserId");
                if (string.IsNullOrEmpty(currentUserId))
                    return Json(new { success = false, redirect = "/Login/Index", message = "Kullanıcı ID'si yok." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_currentUserId", currentUserId)
                };

                var url = ServiceUrl + "MessageService/GetIncomingUserMessageSummaries";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status && apiResult.Response != null)
                {
                    var summaries = JsonConvert.DeserializeObject<List<CompanyChatSummaryViewModel>>(apiResult.Response.ToString());
                    return Json(summaries);
                }
                else
                {
                    return Json(new { success = false, message = "Mesajlar getirilemedi." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        /// <summary>
        /// Yeni bir mesaj gönderir. 
        /// </summary>
        [HttpPost]
        public JsonResult AddMessage([FromBody] MessageViewModel model)
        {
            try
            {
                var senderId = GetCookie("activeUserId");
                if (string.IsNullOrEmpty(senderId))
                    return Json(new { success = false, redirect = "/Login/Index", message = "2Mesaj Özelliğini Kullanmak İçin Lütfen Giriş Yapın." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderid", senderId),
                    new ServiceParameterObject("_receiverid", model.ReceiverId.ToString()),
                    new ServiceParameterObject("_content", model.Content),
                    new ServiceParameterObject("_productid", model.ProductId?.ToString() ?? "")
                };

                var url = ServiceUrl + "MessageService/AddMessage";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status && apiResult.Response != null)
                {
                    var addedMessage = JsonConvert.DeserializeObject<MessageViewModel>(apiResult.Response.ToString());
                    return Json(addedMessage);
                }
                else
                {
                    return Json(new { success = false, message = "Mesaj eklenemedi." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        /// <summary>
        /// Mesajları okundu olarak işaretler.
        /// </summary>
        [HttpPost]
        public JsonResult MarkAsRead(int senderId)
        {
            try
            {
                var receiverId = GetCookie("activeUserId");
                if (string.IsNullOrEmpty(receiverId))
                    return Json(new { success = false, redirect = "/Login/Index", message = "3Mesaj Özelliğini Kullanmak İçin Lütfen Giriş Yapın." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderId", senderId.ToString()),
                    new ServiceParameterObject("_receiverId", receiverId)
                };

                var url = ServiceUrl + "MessageService/MarkMessagesAsRead";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status)
                    return Json(new { success = true });
                else
                    return Json(new { success = false, message = "Okuma işaretlenemedi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        /// <summary>
        /// İki kullanıcı arasındaki konuşma geçmişini getirir.
        /// </summary>
        [HttpPost]
   
        public JsonResult GetMessagesBetweenUsers(int _senderId) 
        {
            try
            {
                var currentUserId = GetCookie("activeUserId");
                if (string.IsNullOrEmpty(currentUserId))
                    return Json(new { success = false, redirect = "/Login/Index", message = "4Mesaj Özelliğini Kullanmak İçin Lütfen Giriş Yapın." });

                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderId", _senderId.ToString()),
                    new ServiceParameterObject("_receiverId", currentUserId)
                };

                var url = ServiceUrl + "MessageService/GetMessagesBetweenUsers";
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                if (apiResult.Status && apiResult.Response != null)
                {
                    var messages = JsonConvert.DeserializeObject<List<MessageViewModel>>(apiResult.Response.ToString());
                    return Json(messages);
                }
                else
                {
                    return Json(new { success = false, message = "Mesajlar getirilemedi." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata oluştu", error = ex.Message });
            }
        }
    }
}