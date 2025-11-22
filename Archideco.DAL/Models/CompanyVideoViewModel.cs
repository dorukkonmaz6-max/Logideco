using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Archideco.DAL.Entities;

namespace Archideco.DAL.Models
{
    public class CompanyVideoViewModel
    {
        public string ThumbnailUrl { get; set; }
        public string VideoName { get; set; }
        public string VideoUrl { get; set; }
    }
}