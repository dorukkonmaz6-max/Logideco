using Archideco.DAL.Context;
using Archideco.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.DAL.Business
{
    public class CompanyArticleBusiness
    {
        public List<CompanyArticleViewModel> GetArticlesByCompanyId(int companyId)
        {
            using (var context = new ArchidecoDbContext())
            {
                var articles = context.Companyarticles
                    .Where(a => a.Companyid == companyId)
                    .Select(a => new CompanyArticleViewModel
                    {
                        Id = a.Id.ToString(),
                        CoverImg = a.Imageurl,
                        ArticleName = a.Title,
                    })
                    .ToList();

                return articles;
            }
        }
    }
}
