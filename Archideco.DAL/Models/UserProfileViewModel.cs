using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class UserProfileViewModel
    {
        public SiteUserViewModel User { get; set; }
        public List<CompanyDetailViewModel> FollowedCompanies { get; set; }
        public List<UserListViewModel> UserLists { get; set; }

    }
}
