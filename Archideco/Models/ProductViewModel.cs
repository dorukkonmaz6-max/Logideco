
namespace Archideco.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string NameTurkish { get; set; }
        public string BrandName { get; set; }
        public string DescriptionTurkish { get; set; }
        public string CompanyName { get; set; }
        public string ImageUrl { get; set; }
        public int Companyid { get; set; }
        public List<ProductImageViewModel> ProductImages { get; set; } = new List<ProductImageViewModel>();
        public List<ProductPropertyViewModel> ProductProperties { get; set; } = new List<ProductPropertyViewModel>();
    }
}
