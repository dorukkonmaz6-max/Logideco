using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.BaseBusiness
{
    public interface IDAO

        {
            T? Get<T>(int id) where T : class;

            T Add<T>(T newItem) where T : class;

            T Update<T>(T newItem) where T : class;

            bool Delete<T>(T oldItem) where T : class;
        }
}


