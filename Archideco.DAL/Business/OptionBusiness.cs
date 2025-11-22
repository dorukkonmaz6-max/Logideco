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
    public class OptionBusiness : BaseBusiness<OptionBusiness>
    {
        public List<Option> GetOptionsByGroupId(int groupId)
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    return context.Options.Where(x => x.Optiongroupid == groupId).ToList();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
