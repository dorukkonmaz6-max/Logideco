using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Archideco.DAL.Entities;

namespace Archideco.DAL.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string NameTurkish { get; set; }
        public string CompanyName {get; set;}
        public string BrandName { get; set; }
        public string DescriptionTurkish { get; set; }
        public string ImageUrl { get; set; }
        public bool IsFeatured { get; set; }
        public List<ProductImageViewModel> ProductImages { get; set; } = new List<ProductImageViewModel>();
    }
}