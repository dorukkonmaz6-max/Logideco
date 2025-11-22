using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class ArticleViewModel
    {
        public int Id { get; set; }
        public int? Readtime { get; set; }
        public string? Thumbnailurl { get; set; }
        public string Category { get; set; }
        public string Title { get; set; }
        public bool? Isactive { get; set; }
    }
}

