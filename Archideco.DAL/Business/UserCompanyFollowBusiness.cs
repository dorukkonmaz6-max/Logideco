using Archideco.DAL.BaseBusiness;
using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Archideco.DAL.Business
{
    public class UserCompanyFollowBusiness : BaseBusiness<SiteUserBusiness> 
    {
        private static UserCompanyFollowBusiness _instance;
        public static UserCompanyFollowBusiness Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new UserCompanyFollowBusiness();
                }
                return _instance;
            }
        }

        private readonly ArchidecoDbContext _context;

        public UserCompanyFollowBusiness()
        {
            _context = new ArchidecoDbContext();
        }

        public UserCompanyFollow AddUserCompanyFollow(int userId, int companyId)
        {
            try
            {
  
                var existingFollow = _context.UserCompanyFollows
                    .FirstOrDefault(x => x.UserId == userId && x.CompanyId == companyId);

                if (existingFollow != null)
                {
          
                    return null;
                }
                var entity = new UserCompanyFollow
                {
                    UserId = userId,
                    CompanyId = companyId,
                    FollowDate = DateTime.Now
                };

                var added = Add<UserCompanyFollow>(entity);
                return added;
            }
            catch
            {
                return null;
            }
        }
        public List<CompanyDetailViewModel> GetFollowedCompaniesWithJoin(int userId)
        {
            var followedCompanies = (from follow in GetAll<UserCompanyFollow>()
                                     join company in CompanyBusiness.Instance.GetAll<Company>()
                                     on follow.CompanyId equals company.Id
                                     where follow.UserId == userId
                                     select new CompanyDetailViewModel
                                     {
                                         CompanyId = company.Id,
                                         CompanyName = company.Companyname,
                                         CompanyLocation = company.Adress,
                                         CompanyDescriptionTurkish = company.Descriptionturkish,
                                         CompanyDescriptionEnglish = company.Descriptionenglish,
                                         CompanyLogoUrl = company.Logourl,
                                         CompanyPhoneNumber = company.Phone,
                                         CompanyWebsiteUrl = company.Website,
                                         Twitter = company.Twitter,
                                         Instagram = company.Instagram,
                                         Youtube = company.Youtube,
                                         Facebook = company.Facebook,
                                         Lınkldn = company.LinkedIn 
                                     }).ToList();

            return followedCompanies;
        }
        public bool UnfollowUserCompany(int userId, int companyId)
        {
            try
            {
           
                var followList = GetAll<UserCompanyFollow>();
                var followEntity = followList.FirstOrDefault(x => x.UserId == userId && x.CompanyId == companyId);

                if (followEntity != null && followEntity.Id > 0)
                {
                    var deleted = Delete<UserCompanyFollow>(followEntity);
                    return deleted;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        public UserCompanyFollow AddUserCompanyFollow(UserCompanyFollow model)
        {
            try
            {
                if (model == null)
                    return null;

          
                model.FollowDate = DateTime.Now;

                var added = Add<UserCompanyFollow>(model);

                if (added != null && added.Id > 0)
                {
                    return added;
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }
        public bool IsUserFollowingCompany(int userId, int companyId)
        {
            var follow = _context.UserCompanyFollows
                .FirstOrDefault(f => f.UserId == userId && f.CompanyId == companyId);
            return follow != null;
        }
    }
}

