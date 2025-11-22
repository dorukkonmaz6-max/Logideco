using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class CompanyChatSummaryViewModel
    {
        public int SenderId { get; set; }
        public string SenderName { get; set; }
        public int UnreadMessageCount { get; set; }
        public DateTime LastSendDate { get; set; }
    }

}
