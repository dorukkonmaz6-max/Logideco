using Archideco.DAL.Entities;
using Archideco.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
   public  class ArticleDetailViewModel
    {
        public Article Article { get; set; }
        public List<ArticleProductViewModel> ArticleProduct { get; set; } = new();
        public List<Article> NewestArticles { get; set; }

        public List<RelevantCompaniesViewModel> RelevantCompanies { get; set; }
    }
}
