using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class ProductPackagesViewModel
    {

            public int Id { get; set; }
            public string PackageName { get; set; }
            public string Description { get; set; }
            public string Buttontext { get; set; }
            public string Buttonurl { get; set; }
            public int ProductCount { get; set; }
            public List<string> ProductImages { get; set; } = new();
        public List<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
    }
}

