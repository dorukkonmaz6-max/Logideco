using Archideco.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class CategoryDetailViewModel
    {
        public List<ProductViewModel> products { get; set; }

        public List<Category> subcategories { get; set; }

        public List<Category> mainCategories { get; set; }

        public Category SelectedCategory { get; set; }

        public List<Company> Companies { get; set; }

        public List<Brand> Brands { get; set; }

        public List<Optiongroup> Optiongroup { get; set; }

    }
}

