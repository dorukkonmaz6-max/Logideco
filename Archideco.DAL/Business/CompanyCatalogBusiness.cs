using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.DAL.Business
{
    public class CompanyCatalogBusiness : BaseBusiness<CompanyCatalogBusiness>
    {
        public List<CompanyCatalogViewModel> GetCatalogsByCompanyId(int companyId)
        {
            using (var context = new ArchidecoDbContext())
            {
                var catalogs = context.Companycatalogs
                    .Where(c => c.Companyid == companyId)
                    .Select(c => new CompanyCatalogViewModel
                    {
                        Id = c.Id,
                        CatalogName = c.Title,
                        CatalogImgUrl = c.Imageurl,
                        CatalogFileUrl = c.Fileurl
                    })
                    .ToList();

                return catalogs;
            }
        }
    }
}
