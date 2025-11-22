using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class CompanyShowcaseViewModel
    {
        public string Showcasetext { get; set; }
        public string Buttontext { get; set; }
        public string Buttonurl { get; set; }
        public string Logourl { get; set; }
        public string Companyname { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public List<string> ProductImages { get; set; } = new();
    }
}