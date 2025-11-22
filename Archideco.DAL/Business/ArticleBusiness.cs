using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Archideco.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Business
{
    public class ArticleBusiness : BaseBusiness<ArticleBusiness>
    {
        public List<Article> GetNewestArticles(int excludeArticleId)
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    return context.Articles
                        .Where(x => x.Isactive == true && x.Id != excludeArticleId)
                        .OrderByDescending(x => x.Publishdate)
                        .Take(2) 
                        .ToList();
                }
            }
            catch (Exception)
            {
                return new List<Article>();
            }
        }

        public List<RelevantCompaniesViewModel> GetCompaniesByArticleProducts(int articleId)
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    var query = from ap in context.ArticleProducts
                                join p in context.Products on ap.ProductId equals p.Id
                                join c in context.Companies on p.Companyid equals c.Id
                                join d in context.Districts on c.Districtid equals d.Id
                                join city in context.Cities on d.Cityid equals city.Id
                                where ap.ArticleId == articleId && c.Isactive == true
                                select new RelevantCompaniesViewModel
                                {
                                    Id = c.Id,
                                    CompanyName = c.Companyname,
                                    LogoUrl = c.Logourl,
                                    CityName = city.Name,
                                    CountryName = c.Origin
                                };

                    var result = query.ToList()
                                      .GroupBy(x => x.Id)
                                      .Select(g => g.First())
                                      .Take(4)
                                      .ToList();

                    return result;
                }
            }
            catch (Exception)
            {
                return new List<RelevantCompaniesViewModel>();
            }
        }
    }
}