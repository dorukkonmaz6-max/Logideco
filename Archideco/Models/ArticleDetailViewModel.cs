using Archideco.DAL.Entities;


namespace Archideco.Models
{
    public class ArticleDetailViewModel
    {
        public Article Article { get; set; }


        public List<ArticleProductViewModel> ArticleProduct { get; set; } = new();

        public List<Article> NewestArticles { get; set; } = new();

        public List<RelevantCompaniesViewModel> RelevantCompanies { get; set; } 
    }
}
