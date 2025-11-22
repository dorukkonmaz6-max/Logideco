using Archideco.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class HomePageViewModel
    {
        public string FirstSideCategoryName { get; set; }
        public string SecondSideCategoryName { get; set; }
        public string ThirdSideCategoryName { get; set; }
        public string FourthSideCategoryName { get; set; }
        public List<ProductViewModel> FirstSideProducts { get; set; }
        public List<ProductViewModel> SecondSideProducts { get; set; }
        public List<ProductViewModel> ThirdSideProducts { get; set; }
        public List<ProductViewModel> FourthSideProducts { get; set; }
        public List<HomeSliderViewModel> homeSlider { get; set; }

        public List<HeroContentViewModel> heroContent { get; set; }

        public List<ArticleViewModel> ArticlesContent { get; set; }

        public List<CompanyShowcaseViewModel> CompanyShowcase { get; set; }

        public List<FeaturedCompaniesViewModel> FeaturedCompanies { get; set; }

        public List<ProductPackagesViewModel> ProductPackages { get; set; }
    }
}