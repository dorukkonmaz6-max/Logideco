using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.DAL.Business
{
    public class MessageBusiness : BaseBusiness<MessageBusiness>
    {

        /// <summary>
        /// Veritabanına yeni bir mesaj ekler. senderId ve receiverId 'UserId' olmalıdır çünkü companyid = 0 demek kurumsal olmayan site kullanıcısı demek.
        /// </summary>
        public MessageViewModel AddMessage(int senderId, int receiverId, string content, int? productId = null)
        {
            if (senderId > 0 && receiverId > 0 && !string.IsNullOrWhiteSpace(content))
            {
                // TODO: 'content' alanı burada şifrelenebilir
                var message = new Message
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Content = content,
                    SendDate = DateTime.Now,
                    ReadDate = null,
                    ProductId = productId
                };

                using (var context = new ArchidecoDbContext())
                {
                    context.Messages.Add(message);
                    context.SaveChanges();
                }

                // TODO: 'content' alanı şifrelendiyse burada şifresi çözülebilir
                return new MessageViewModel
                {
                    Id = message.Id,
                    SenderId = message.SenderId,
                    ReceiverId = message.ReceiverId,
                    Content = message.Content,
                    SendDate = message.SendDate,
                    ReadDate = message.ReadDate,
                    ProductId = message.ProductId
                };
            }
            return null;
        }

        /// <summary>
        /// İki 'UserId' arasındaki tüm konuşma geçmişini getirir.
        /// </summary>
        public List<MessageViewModel> GetMessagesBetweenUsers(int senderUserId, int receiverUserId)
        {
            if (senderUserId > 0 && receiverUserId > 0)
            {
                using (var context = new ArchidecoDbContext())
                {
                    var messages = context.Messages
                        .Where(m =>
                            (m.SenderId == senderUserId && m.ReceiverId == receiverUserId) ||
                            (m.SenderId == receiverUserId && m.ReceiverId == senderUserId))
                        .OrderBy(m => m.SendDate)
                        .ToList(); // Önce listeyi çek

                    // Şifre çözme işlemi (eğer yapıldıysa) burada yapılmalı
                    return messages.Select(m => new MessageViewModel
                    {
                        Id = m.Id,
                        SenderId = m.SenderId,
                        ReceiverId = m.ReceiverId,
                        Content = m.Content, // TODO: Şifreyi burada çöz
                        SendDate = m.SendDate,
                        ReadDate = m.ReadDate,
                        ProductId = m.ProductId
                    }).ToList();
                }
            }
            return new List<MessageViewModel>();
        }

        /// <summary>
        /// İki 'UserId' arasındaki mesajları okundu olarak işaretler.
        /// </summary>
        public void MarkMessagesAsRead(int senderId, int receiverId)
        {
            using (var context = new ArchidecoDbContext())
            {
                var unreadMessages = context.Messages
                    .Where(m => m.SenderId == senderId && m.ReceiverId == receiverId && m.ReadDate == null)
                    .ToList();

                foreach (var msg in unreadMessages)
                {
                    msg.ReadDate = DateTime.Now;
                }
                context.SaveChanges();
            }
        }
        public MessageViewModel GetLastMessageBetweenUsers(int user1Id, int user2Id)
        {
            using (var context = new ArchidecoDbContext())
            {
                var message = context.Messages
                    .Where(m =>
                        (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                        (m.SenderId == user2Id && m.ReceiverId == user1Id))
                    .OrderByDescending(m => m.SendDate)
                    .FirstOrDefault();

                if (message == null) return null;

                return new MessageViewModel
                {
                    Id = message.Id,
                    SenderId = message.SenderId,
                    ReceiverId = message.ReceiverId,
                    Content = message.Content, // TODO: Şifreyi burada çöz
                    SendDate = message.SendDate,
                    ReadDate = message.ReadDate,
                    ProductId = message.ProductId
                };
            }
        }
        public int GetUserIdWithCompanyId(int companyId)
        {
            using (var context = new ArchidecoDbContext())
            {
                var user = context.Siteusers
                                .FirstOrDefault(u => u.Companyid == companyId);

                if (user != null)
                {
                    return user.Id;
                }
                return 0; 
            }
        }

        /// <summary>
        /// BİR KULLANICI'nın (UserId) dahil olduğu tüm konuşma özetlerini getirir.
        /// (Senin başlattıkların dahil)
        /// </summary>ayse@gmail.com
        public List<CompanyChatSummaryViewModel> GetIncomingUserMessageSummaries(int currentUserId)
        {
            using (var context = new ArchidecoDbContext())
            {
                // 1. ADIM: 'currentUserId'nin (yani "benim") dahil olduğu TÜM mesajları al
                // (Gönderen veya Alıcı olduğum)
                var allMyMessages = context.Messages
                    .Where(m => m.ReceiverId == currentUserId || m.SenderId == currentUserId)
                    .AsNoTracking();

                // 2. ADIM: Konuştuğum "diğer" kişilerin (Conversation Partner)
                //          benzersiz ID'lerini bul.
                var otherUserIds = allMyMessages
                                    .Select(m => m.SenderId) // Tüm gönderenleri al
                                    .Union(allMyMessages.Select(m => m.ReceiverId)) // Tüm alıcıları al
                                    .Distinct() // Tekilleştir
                                    .Where(id => id != currentUserId) // Kendimi listeden çıkar
                                    .ToList();

                if (!otherUserIds.Any())
                {
                    // Hiç konuşmam yoksa boş liste dön
                    return new List<CompanyChatSummaryViewModel>();
                }

                // 3. ADIM: Bu "diğer" kişilerin 'SiteUser' ve 'Company' bilgilerini çek
                // (Senin Bireysel / Şirket mantığını uygulamak için)
                var otherUsersInfo = (
                    from u in context.Siteusers
                    join c in context.Companies on u.Companyid equals c.Id into companyJoin
                    from cj in companyJoin.DefaultIfEmpty()
                    where otherUserIds.Contains(u.Id)
                    select new
                    {
                        UserId = u.Id,
                        FirstName = u.Firstname,
                        LastName = u.Lastname,
                        CompanyId = u.Companyid,
                        CompanyName = cj.Companyname
                    }
                ).ToList();

                // 4. ADIM: Her "diğer kişi" için özet listesini oluştur
                var summaries = new List<CompanyChatSummaryViewModel>();

                foreach (var otherUser in otherUsersInfo)
                {
                    // Bu "diğer kullanıcı" (otherUser.UserId) ile olan konuşmayı filtrele
                    var conversationMessages = allMyMessages
                        .Where(m => m.SenderId == otherUser.UserId || m.ReceiverId == otherUser.UserId);

                    if (conversationMessages.Any())
                    {
                        summaries.Add(new CompanyChatSummaryViewModel
                        {
                            // Konuştuğum kişinin UserId'si
                            SenderId = otherUser.UserId,

                            SenderName = (otherUser.CompanyId == null || otherUser.CompanyId == 0)
                                         ? $"{otherUser.FirstName} {otherUser.LastName}"
                                         : otherUser.CompanyName,

                            // Okunmamış: SADECE BANA GELEN (Alıcısı 'ben' olan) ve okunmamış mesajları say
                            UnreadMessageCount = conversationMessages
                                .Count(m => m.SenderId == otherUser.UserId &&
                                            m.ReceiverId == currentUserId &&
                                            m.ReadDate == null),

                            LastSendDate = conversationMessages.Max(m => m.SendDate)
                        });
                    }
                }

                return summaries.OrderByDescending(x => x.LastSendDate).ToList();
            }
        }
    }
}