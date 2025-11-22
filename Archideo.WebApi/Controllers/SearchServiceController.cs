using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SearchServiceController : ControllerBase
    {
        CompanyBusiness companyBusiness = CompanyBusiness.Instance;
        ProductBusiness productBusiness = ProductBusiness.Instance;

        /// <summary>
        /// Girilen arama metnine göre hem ürünleri hem de firmaları arar
        /// Türkçe karakter farklarını normalize eder
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("SearchAll")]
        public string SearchAll(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var searchTextRaw = _parameters.FirstOrDefault(x => x.Key == "_searchText")?.Value;

                if (string.IsNullOrWhiteSpace(searchTextRaw))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Arama kelimesi boş olamaz.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var normalizedSearchText = NormalizeTurkishText(searchTextRaw.Trim());


                var allCompanies = companyBusiness.GetAll<Company>().ToList();
                var matchedCompanies = allCompanies
                    .Where(c => !string.IsNullOrEmpty(c.Companyname) &&
                        NormalizeTurkishText(c.Companyname).Contains(normalizedSearchText))
                    .Select(c => new
                    {
                        c.Id,
                        c.Companyname,
                        LogoUrl = c.Logourl
                    })
                    .ToList();

                var allProducts = productBusiness.GetAll<Product>().ToList();
                var filteredProducts = allProducts
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.Nameturkish) && NormalizeTurkishText(p.Nameturkish).Contains(normalizedSearchText)) ||
                        (!string.IsNullOrEmpty(p.Nameenglish) && NormalizeTurkishText(p.Nameenglish).Contains(normalizedSearchText)) ||
                        (!string.IsNullOrEmpty(p.Descriptionturkish) && NormalizeTurkishText(p.Descriptionturkish).Contains(normalizedSearchText)) ||
                        (!string.IsNullOrEmpty(p.Descriptionenglish) && NormalizeTurkishText(p.Descriptionenglish).Contains(normalizedSearchText)) ||
                        (!string.IsNullOrEmpty(p.Productcode) && NormalizeTurkishText(p.Productcode).Contains(normalizedSearchText))
                    )
                    .ToList();

                var productIds = filteredProducts.Select(p => p.Id).ToList();


                var productImages = new Dictionary<int, string>();
                if (productIds.Any())
                {
                    var allProductImages = productBusiness.GetAll<Productimage>().ToList();
                    productImages = allProductImages
                        .Where(pi => pi.Productid.HasValue && productIds.Contains(pi.Productid.Value) && pi.Isactive == true)
                        .OrderBy(pi => pi.Imageorder ?? int.MaxValue)
                        .GroupBy(pi => pi.Productid.Value)
                        .ToDictionary(g => g.Key, g => g.First().Imageurl);
                }

   
                var matchedProducts = filteredProducts
                    .Select(p => new
                    {
                        p.Id,
                        p.Nameturkish,
                        ProductImageUrl = productImages.ContainsKey(p.Id)
                            ? productImages[p.Id]
                            : "/images/no-image.png"
                    })
                    .ToList();

                var result = new
                {
                    Companies = matchedCompanies,
                    Products = matchedProducts
                };

                if (matchedProducts.Any() || matchedCompanies.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Arama sonucuna göre eşleşen ürün ve/veya firmalar getirildi.",
                        Response = JsonConvert.SerializeObject(result),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Eşleşen ürün veya firma bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Arama sırasında hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Türkçe karakterleri İngilizce benzerleriyle değiştirerek normalize eder.
        /// Küçük harfe çevirir ve boşlukları kırpar.
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private string NormalizeTurkishText(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            text = text.ToLower(); 

  
            text = text.Replace('ğ', 'g')
                       .Replace('ü', 'u')
                       .Replace('ş', 's')
                       .Replace('ı', 'i')
                       .Replace('ö', 'o')
                       .Replace('ç', 'c')
                       .Replace('İ', 'i'); 

            text = Regex.Replace(text, @"\s+", " ").Trim();

            return text;
        }

    }
}
