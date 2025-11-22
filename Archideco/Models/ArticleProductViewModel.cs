using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.Models
{
    public class ArticleProductViewModel
    {

        public int Id { get; set; }                // ArticleProduct Id
        public string ProductName { get; set; }    // Ürün ismi
        public string ProductDescription { get; set; } // Ürün açıklaması
        public string ProductImage { get; set; }  // Ürün görselleri
        public string ButtonName { get; set; }     // Buton üzerindeki yazı
        public string ButtonUrl { get; set; }      // Butonun yönlen
        public string Companyid { get; set; }
    }
}