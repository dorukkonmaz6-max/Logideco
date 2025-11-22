using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool Accepteduseragreement { get; set; }
        public bool Acceptedprivacypolicy { get; set; }
        public DateTime Createddate { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public int CompanyId { get; set; }

    }
}
