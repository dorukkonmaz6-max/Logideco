using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class HeroContentViewModel
    {
        public string Maintitle { get; set; } 
        public string Buttontext { get; set; } 
        public string Buttonurl { get; set; }
    }
}
