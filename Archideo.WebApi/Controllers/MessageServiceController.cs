using Archideco.CommonObject;
using Archideco.DAL.Business;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MessageServiceController : ControllerBase
    {
        private readonly MessageBusiness messageBusiness = new MessageBusiness();

        [HttpPost("AddMessage")]
        public IActionResult AddMessage([FromBody] List<ServiceParameterObject> _parameters)
        {
            var senderIdStr = _parameters.FirstOrDefault(p => p.Key == "_senderid")?.Value;
            var receiverIdStr = _parameters.FirstOrDefault(p => p.Key == "_receiverid")?.Value;
            var content = _parameters.FirstOrDefault(p => p.Key == "_content")?.Value;
            var productIdStr = _parameters.FirstOrDefault(p => p.Key == "_productid")?.Value;

            if (int.TryParse(senderIdStr, out var senderId) &&
                int.TryParse(receiverIdStr, out var receiverId) &&
                !string.IsNullOrWhiteSpace(content))
            {
                int? productId = int.TryParse(productIdStr, out var prodId) ? prodId : (int?)null;
                var message = messageBusiness.AddMessage(senderId, receiverId, content, productId);

                if (message != null)
                {
                    var jsonResponse = JsonConvert.SerializeObject(message);
                    return Ok(new { Status = true, Response = jsonResponse, Message = "Success" });
                }
            }
            return BadRequest(new { Status = false, Response = "", Message = "Mesaj eklenemedi." });
        }

        [HttpPost("GetMessagesBetweenUsers")]
        public string GetMessagesBetweenUsers(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var senderIdStr = _parameters.FirstOrDefault(p => p.Key == "_senderId")?.Value;
                var receiverIdStr = _parameters.FirstOrDefault(p => p.Key == "_receiverId")?.Value;

                if (!int.TryParse(senderIdStr, out int senderId) || !int.TryParse(receiverIdStr, out int receiverId))
                {
                    return JsonConvert.SerializeObject(new ApiResult() { Code = 400, Message = "Geçersiz User ID'leri." });
                }

                var messages = messageBusiness.GetMessagesBetweenUsers(senderId, receiverId);

                if (messages == null || !messages.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult() { Code = 400, Message = "Mesaj bulunamadı." });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 200,
                    Message = "Mesajlar başarıyla getirildi.",
                    Response = JsonConvert.SerializeObject(messages),
                    Status = true
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult() { Code = 500, Message = "Mesajlar getirilirken hata oluştu." });
            }
        }

        [HttpPost("GetIncomingUserMessageSummaries")]
        public IActionResult GetIncomingUserMessageSummaries([FromBody] List<ServiceParameterObject> parameters)
        {
            var currentUserIdStr = parameters.FirstOrDefault(p => p.Key == "_currentUserId")?.Value;

            if (int.TryParse(currentUserIdStr, out var currentUserId))
            {
                var summaries = messageBusiness.GetIncomingUserMessageSummaries(currentUserId);
                var jsonResponse = JsonConvert.SerializeObject(summaries);
                return Ok(new { Status = true, Response = jsonResponse, Message = "Success" });
            }
            return BadRequest(new { Status = false, Response = "", Message = "Geçersiz UserId." });
        }

        [HttpPost("MarkMessagesAsRead")]
        public IActionResult MarkMessagesAsRead([FromBody] List<ServiceParameterObject> parameters)
        {
            var senderIdStr = parameters.FirstOrDefault(p => p.Key == "_senderId")?.Value;
            var receiverIdStr = parameters.FirstOrDefault(p => p.Key == "_receiverId")?.Value;

            if (int.TryParse(senderIdStr, out var senderId) && int.TryParse(receiverIdStr, out var receiverId))
            {
                messageBusiness.MarkMessagesAsRead(senderId, receiverId);
                return Ok(new { Status = true, Response = "", Message = "Mesajlar okundu olarak işaretlendi." });
            }
            return BadRequest(new { success = false, message = "Geçersiz parametreler." });
        }

        [HttpPost("GetLastMessageBetweenUsers")]
        public IActionResult GetLastMessageBetweenUsers([FromBody] List<ServiceParameterObject> parameters)
        {
            var user1IdStr = parameters.FirstOrDefault(p => p.Key == "_user1Id")?.Value;
            var user2IdStr = parameters.FirstOrDefault(p => p.Key == "_user2Id")?.Value;

            if (int.TryParse(user1IdStr, out var user1Id) && int.TryParse(user2IdStr, out var user2Id))
            {
                var message = messageBusiness.GetLastMessageBetweenUsers(user1Id, user2Id);
                if (message != null)
                    return Ok(message);
                return NotFound(new { success = false, message = "Mesaj bulunamadı." });
            }
            else
            {
                return BadRequest(new { success = false, message = "Geçersiz User ID'leri." });
            }
        }

        [HttpPost("GetUserIdWithCompanyId")]
        public IActionResult GetUserIdWithCompanyId([FromBody] List<ServiceParameterObject> parameters)
        {
            var companyIdStr = parameters.FirstOrDefault(p => p.Key == "_companyId")?.Value;
            if (int.TryParse(companyIdStr, out int companyId))
            {
                var userId = messageBusiness.GetUserIdWithCompanyId(companyId);

                if (userId > 0)
                {
                    var jsonResponse = JsonConvert.SerializeObject(new { Id = userId });
                    return Ok(new { Status = true, Response = jsonResponse, Message = "Success" });
                }
                return NotFound(new { Status = false, Message = "Bu şirkete ait mesaj atılabilecek bir kullanıcı bulunamadı." });
            }
            return BadRequest(new { Status = false, Message = "Geçersiz CompanyId." });
        }
    }
}