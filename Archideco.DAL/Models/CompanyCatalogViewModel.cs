using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Archideco.DAL.Entities;

namespace Archideco.DAL.Models
{
    public class CompanyCatalogViewModel
    {
        public int Id { get; set; }
        public string CatalogName { get; set; }
        public string CatalogImgUrl { get; set; }
        public string CatalogFileUrl { get; set; }
    }
}