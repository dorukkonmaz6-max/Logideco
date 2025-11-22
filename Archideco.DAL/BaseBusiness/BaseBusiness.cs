using Archideco.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.BaseBusiness
{
    public class BaseBusiness<T> : IDAO where T : BaseBusiness<T>, new()
    {
        private static T _instance = new T();

        public static T Instance { get { return _instance; } }

        public U Add<U>(U newItem) where U : class
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    context.Add(newItem);
                    context.SaveChanges();
                    return newItem;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Delete<U>(U oldItem) where U : class
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    context.Remove<U>(oldItem);
                    var numberOfDeleted = context.SaveChanges();
                    return numberOfDeleted > 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public U? Get<U>(int id) where U : class
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    var entity = context.Set<U>().Find(id);
                    return entity;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<U> GetAll<U>() where U : class
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    return context.Set<U>().ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public U Update<U>(U newItem) where U : class
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    context.Update<U>(newItem);
                    var numberOfUpdated = context.SaveChanges();
                    return numberOfUpdated > 0 ? newItem : throw new InvalidOperationException("Update failed");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
