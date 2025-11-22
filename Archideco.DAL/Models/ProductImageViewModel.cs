using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class ProductImageViewModel
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string? ImageName { get; set; }
        public bool? IsPrimary { get; set; }
        public string? AltTextTurkish { get; set; }
        public string? AltTextEnglish { get; set; }
        public int? ImageOrder { get; set; }
    }
}
