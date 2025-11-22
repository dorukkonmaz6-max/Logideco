using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Archideco.DAL.Entities;

namespace Archideco.DAL.Models
{
    public class CompanyArticleViewModel
    {
        public string Id { get; set; }
        public string CoverImg { get; set; }
        public string ArticleName { get; set; }
    }
}