using Archideco.DAL.Models;


namespace Archideco.DAL.Models
{
    public class CompanyDetailViewModel
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLocation { get; set; }
        public string CompanyDescriptionTurkish { get; set; }
        public string CompanyDescriptionEnglish { get; set; }
        public string CompanyTaxNumber { get; set; }
        public string CompanyTradeTitle { get; set; }
        public string CompanyProfessionGroup { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string Origin { get; set; }
        public string CompanyAuthorized { get; set; }
        public string CompanyBannerUrl { get; set; }
        public string CompanyWebsiteUrl { get; set; }
        public string CompanyAdress { get; set; }
        public string CompanyPhoneNumber { get; set; }
        public string CompanyFaxNumber { get; set; }

        public string Twitter { get; set; }

        public string Instagram { get; set; }

        public string Youtube { get; set; }

        public string Lınkldn { get; set; }

        public string Facebook { get; set; }
        public bool IsFollowed { get; set; }



        public List<ProductViewModel> Products { get; set; }
        public List<CompanyCatalogViewModel> CompanyCatalogs { get; set; }
        public List<CompanyVideoViewModel> CompanyVideos { get; set; }
        public List<CompanyArticleViewModel> CompanyArticles { get; set; }
    }
}

