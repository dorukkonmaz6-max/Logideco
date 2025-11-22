using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class FeaturedCompaniesViewModel
    {
        public int Id { get; set; }
        public int Companyid { get; set; }
        public string Companyname { get; set; }
        public string Showcasetext { get; set; }
        public string Buttontext { get; set; }
        public string Buttonurl { get; set; }
        public string Logourl { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public int Displayorder { get; set; }
        public bool Isactive { get; set; }

        public string CoverImageUrl { get; set; }
        public List<string> ProductImages { get; set; } = new();
    }
}