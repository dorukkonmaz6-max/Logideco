using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class CompanyViewModel
    {
        public int Id { get; set; }
        public string Companyname { get; set; }
        public string? LogoUrl { get; set; }
        public string? CountryName { get; set; }
        public string? CityName { get; set; }
        public string? CompanyAuthorized { get; internal set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
