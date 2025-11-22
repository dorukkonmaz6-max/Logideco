using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class SiteUserViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } 
        public string Lastname { get; set; }  
        public string Email { get; set; }
        public string Phone { get; set; }

        public string ProfilePicture { get; set; }

        public bool AcceptedUserAgreement { get; set; } 
        public bool AcceptedPrivacyPolicy { get; set; } 
    }
}
