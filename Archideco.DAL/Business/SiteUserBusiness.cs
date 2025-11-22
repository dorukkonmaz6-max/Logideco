using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Business
{
    public class SiteUserBusiness : BaseBusiness<SiteUserBusiness>
    {
        public Siteuser GetUserByUsernameAndPassword(string userName, string password)
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {

                    var user = context.Siteusers.FirstOrDefault(x => x.Email == userName && x.Passwordhash == password);
                    return user;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool PasswordValidation(string oldPassword, int id)
        {
            using var ctx = new ArchidecoDbContext();

            return ctx.Siteusers.Any(x => x.Id == id && x.Passwordhash == oldPassword);
        }
    }

}