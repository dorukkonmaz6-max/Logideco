using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.DAL.Business
{
    public class CompanyVideoBusiness : BaseBusiness<CompanyVideoBusiness>
    {
        public List<CompanyVideoViewModel> GetVideosByCompanyId(int companyId)
        {
            using (var context = new ArchidecoDbContext())
            {
                var videos = context.Companyvideos
                    .Where(v => v.Companyid == companyId)
                    .Select(v => new CompanyVideoViewModel
                    {

                        VideoName = v.Title,
                        VideoUrl = v.Videourl,
                        ThumbnailUrl = v.Thumbnailurl
                    })
                    .ToList();

                return videos;
            }
        }
    }
}
