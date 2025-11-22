using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Archideco.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string? Companyname { get; set; }
        public string? Website { get; set; }
        public int? Countryid { get; set; }
        public int? Cityid { get; set; }
        public int? Districtid { get; set; }
        public string? Professiongroup { get; set; }
        public string? Taxnumber { get; set; }
        public string? Tradetitle { get; set; }
        public string? Descriptionturkish { get; set; }
        public string? Descriptionenglish { get; set; }
        public int? Productcount { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime? Registrationdate { get; set; }
        public bool? Isactive { get; set; }
        public int? Featuredorder { get; set; }
    }
}
