using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class HomeSliderViewModel
    {
        public string? TitleTurkish { get; set; }
        public string? TitleEnglish { get; set; }
        public string? DescriptionTurkish { get; set; }
        public string? DescriptionEnglish { get; set; }
        public string? ButtonTextTurkish { get; set; }
        public string? ButtonTextEnglish { get; set; }
        public string? ImageUrl { get; set; }
        public string? ButtonUrl { get; set; }
        public bool? IsActive { get; set; }
    }
}