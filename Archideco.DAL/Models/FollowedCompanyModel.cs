using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class FollowedCompanyModel
    {
        public int CompanyId { get; set; }
        public string? Companyname { get; set; }
        public string? Website { get; set; }
        public string? Professiongroup { get; set; }
        public string? Taxnumber { get; set; }
        public string? Tradetitle { get; set; }
        public string? Descriptionturkish { get; set; }
        public string? Descriptionenglish { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Adress { get; set; }
        public string? Logourl { get; set; }
        public string? Coverimgurl { get; set; }
        public bool? Isactive { get; set; }
    }
}
