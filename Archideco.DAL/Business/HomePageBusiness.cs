using Archideco.DAL.Context;
using Archideco.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq; // FirstOrDefault, Where, Select, ToList vb. için GEREKLİ
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // Bu using GEREKLİ olabilir
using Archideco.DAL.Entities;         // HomePageCategorySetting ve Category için GEREKLİ

namespace Archideco.DAL.Business
{
    public class HomePageBusiness
    {
        private static HomePageBusiness instance;
        private HomePageBusiness()
        {

        }
        public static HomePageBusiness GetInstance()
        {
            if (instance == null)
            {
                instance = new HomePageBusiness();
            }
            return instance;
        }

        public HomePageViewModel GetHomePage()
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    // ---------- 1. YENİ EKLENEN KISIM: Ayarları Oku ----------
                    var settings = context.HomePageCategorySettings
                                        .Where(s => s.DisplayOrder >= 1 && s.DisplayOrder <= 4)
                                        .Select(s => new { s.DisplayOrder, s.MainCategoryId })
                                        .ToList();

                    // Ayarlardan ID'leri al (Null ise varsayılan eski ID'leri kullan)
                    int firstSlotMainId = settings.FirstOrDefault(s => s.DisplayOrder == 1)?.MainCategoryId ?? 7;
                    int secondSlotMainId = settings.FirstOrDefault(s => s.DisplayOrder == 2)?.MainCategoryId ?? 11;
                    int thirdSlotMainId = settings.FirstOrDefault(s => s.DisplayOrder == 3)?.MainCategoryId ?? 82;
                    int fourthSlotMainId = settings.FirstOrDefault(s => s.DisplayOrder == 4)?.MainCategoryId ?? 9;
                    // ---------- YENİ EKLENEN KISIM SONU ----------


                    // ---------- FirstSide (ID Değişikliği) ----------
                    var FirstSideCategoryIds = context.Categories
                            .Where(x => x.Maincategoryid == firstSlotMainId) // Dinamik ID
                            .Select(x => x.Id)
                            .ToList();

                    // Bu sorgu bloğu aynı kaldı, sadece yukarıdaki ID dinamikleşti
                    var firstSideProducts = (from p in context.Products
                                             join pc in context.Productcategories on p.Id equals pc.ProductId
                                             join c in context.Companies on p.Companyid equals c.Id
                                             where p.Isfeatured == true && FirstSideCategoryIds.Contains(pc.CategoryId ?? 0)
                                             select new ProductViewModel
                                             {
                                                 Id = p.Id,
                                                 CompanyName = c.Companyname,
                                                 NameTurkish = p.Nameturkish,
                                                 // ImageUrl alt sorgusu aynı kaldı
                                                 ImageUrl = context.Productimages
                                                     .Where(pi => pi.Productid == p.Id)
                                                     .OrderByDescending(pi => pi.Isprimary)
                                                     .ThenBy(pi => pi.Id)
                                                     .Select(pi => pi.Imageurl)
                                                     .FirstOrDefault()
                                             }).Take(15).ToList();


                    // ---------- SecondSide (ID Değişikliği) ----------
                    var SecondSideCategoryIds = context.Categories
                            .Where(x => x.Maincategoryid == secondSlotMainId) // Dinamik ID
                            .Select(x => x.Id)
                            .ToList();

                    // Bu sorgu bloğu aynı kaldı
                    var secondSideProducts = (from p in context.Products
                                              join pc in context.Productcategories on p.Id equals pc.ProductId
                                              join c in context.Companies on p.Companyid equals c.Id
                                              where p.Isfeatured == true && SecondSideCategoryIds.Contains(pc.CategoryId ?? 0)
                                              select new ProductViewModel
                                              {
                                                  Id = p.Id,
                                                  CompanyName = c.Companyname,
                                                  NameTurkish = p.Nameturkish,
                                                  // ImageUrl alt sorgusu aynı kaldı
                                                  ImageUrl = context.Productimages
                                                      .Where(pi => pi.Productid == p.Id)
                                                      .OrderByDescending(pi => pi.Isprimary)
                                                      .ThenBy(pi => pi.Id)
                                                      .Select(pi => pi.Imageurl)
                                                      .FirstOrDefault()
                                              }).Take(15).ToList();


                    // ---------- ThirdSide (ID Değişikliği) ----------
                    var ThirdSideCategoryIds = context.Categories
                            .Where(x => x.Maincategoryid == thirdSlotMainId) // Dinamik ID
                            .Select(x => x.Id)
                            .ToList();

                    // Bu sorgu bloğu aynı kaldı
                    var thirdSideProducts = (from p in context.Products
                                             join pc in context.Productcategories on p.Id equals pc.ProductId
                                             join c in context.Companies on p.Companyid equals c.Id
                                             where p.Isfeatured == true && ThirdSideCategoryIds.Contains(pc.CategoryId ?? 0)
                                             select new ProductViewModel
                                             {
                                                 Id = p.Id,
                                                 CompanyName = c.Companyname,
                                                 NameTurkish = p.Nameturkish,
                                                 // ImageUrl alt sorgusu aynı kaldı
                                                 ImageUrl = context.Productimages
                                                     .Where(pi => pi.Productid == p.Id)
                                                     .OrderByDescending(pi => pi.Isprimary)
                                                     .ThenBy(pi => pi.Id)
                                                     .Select(pi => pi.Imageurl)
                                                     .FirstOrDefault()
                                             }).Take(15).ToList();


                    // ---------- FourthSide (ID Değişikliği) ----------
                    var FourthSideCategoryIds = context.Categories
                            .Where(x => x.Maincategoryid == fourthSlotMainId) // Dinamik ID
                            .Select(x => x.Id)
                            .ToList();

                    // Bu sorgu bloğu aynı kaldı
                    var fourthSideProducts = (from p in context.Products
                                              join pc in context.Productcategories on p.Id equals pc.ProductId
                                              join c in context.Companies on p.Companyid equals c.Id
                                              where p.Isfeatured == true && FourthSideCategoryIds.Contains(pc.CategoryId ?? 0)
                                              select new ProductViewModel
                                              {
                                                  Id = p.Id,
                                                  CompanyName = c.Companyname,
                                                  NameTurkish = p.Nameturkish,
                                                  // ImageUrl alt sorgusu aynı kaldı
                                                  ImageUrl = context.Productimages
                                                      .Where(pi => pi.Productid == p.Id)
                                                      .OrderByDescending(pi => pi.Isprimary)
                                                      .ThenBy(pi => pi.Id)
                                                      .Select(pi => pi.Imageurl)
                                                      .FirstOrDefault()
                                              }).Take(15).ToList();


                    // ---------- Kategori Adları (ID Değişikliği) ----------
                    // Bu sorguların yapısı aynı kaldı, sadece ID'ler dinamikleşti.
                    var firstSideCategoryName = context.Categories
                            .Where(c => c.Id == firstSlotMainId) // Dinamik ID
                            .Select(c => c.Nameturkish)
                            .FirstOrDefault();

                    var secondSideCategoryName = context.Categories
                            .Where(c => c.Id == secondSlotMainId) // Dinamik ID
                            .Select(c => c.Nameturkish)
                            .FirstOrDefault();

                    var thirdSideCategoryName = context.Categories
                            .Where(c => c.Id == thirdSlotMainId) // Dinamik ID
                            .Select(c => c.Nameturkish)
                            .FirstOrDefault();

                    var fourthSideCategoryName = context.Categories
                            .Where(c => c.Id == fourthSlotMainId) // Dinamik ID
                            .Select(c => c.Nameturkish)
                            .FirstOrDefault();


                    // ---------- DİĞER İÇERİKLER (Değişiklik Yok - Tam Hali) ----------
                    var homeSlider = (from h in context.Homesliders
                                      select ( // Parantez gereksiz olabilir ama orijinal kodda vardı
                                      new HomeSliderViewModel()
                                      {
                                          ButtonTextTurkish = h.Buttontextturkish,
                                          ImageUrl = h.Imageurl,
                                          DescriptionTurkish = h.Descriptionturkish,
                                          TitleTurkish = h.Titleturkish,
                                          ButtonUrl = h.Buttonurl
                                      }
                                      )).ToList();


                    var heroContent = (from h in context.Herocontents
                                       select ( // Parantez gereksiz olabilir
                                       new HeroContentViewModel()
                                       {
                                           Buttontext = h.Buttontext,
                                           Buttonurl = h.Buttonurl,
                                           Maintitle = h.Maintitle,
                                       }
                                       )).ToList();

                    var articlecontent = (from a in context.Articles
                                          select ( // Parantez gereksiz olabilir
                                          new ArticleViewModel()
                                          {
                                              Id = a.Id,
                                              Title = a.Title,
                                              Readtime = a.Readtime,
                                              Category = a.Category,
                                              Thumbnailurl = a.Thumbnailurl,
                                              Isactive = a.Isactive,
                                          }
                                          )).ToList();

                    var companyShowcase = context.Companyshowcases
                                .Include(c => c.Company)
                                    .ThenInclude(co => co.District)
                                        .ThenInclude(d => d.City)
                                            .ThenInclude(ci => ci.Country)
                                .Select(c => new CompanyShowcaseViewModel()
                                {
                                    Showcasetext = c.Showcasetext,
                                    Buttontext = c.Buttontext,
                                    Logourl = c.Company.Logourl,
                                    Buttonurl = c.Buttonurl,
                                    Companyname = c.Company.Companyname,
                                    CityName = c.Company.District != null ? c.Company.District.City.Name : null,
                                    CountryName = c.Company.District != null ? c.Company.District.City.Country.Name : null,
                                    ProductImages = context.Productimages
                                        .Where(pi => pi.Product.Companyid == c.Companyid)
                                        .Select(pi => pi.Imageurl)
                                        .Take(3)
                                        .ToList()
                                }).ToList();


                    var featuredCompanies = (from fc in context.Featuredcompanies
                                             join co in context.Companies.Include(c => c.District)
                                                                         .ThenInclude(d => d.City)
                                                                         .ThenInclude(ci => ci.Country)
                                                on fc.Companyid equals co.Id
                                             where fc.Isactive == true
                                             orderby fc.Displayorder
                                             select new FeaturedCompaniesViewModel()
                                             {
                                                 Id = fc.Id,
                                                 Companyid = co.Id,
                                                 Showcasetext = fc.Showcasetext ?? "",
                                                 Buttontext = fc.Buttontext ?? "Mesaj At",
                                                 Buttonurl = fc.Buttonurl ?? "#",
                                                 Logourl = co.Logourl,
                                                 CoverImageUrl = co.Coverimgurl,
                                                 Companyname = co.Companyname,
                                                 CityName = co.District != null ? co.District.City.Name : null,
                                                 CountryName = co.District != null ? co.District.City.Country.Name : null,
                                                 ProductImages = (from pi in context.Productimages
                                                                  join p in context.Products on pi.Productid equals p.Id
                                                                  where p.Companyid == co.Id
                                                                  select pi.Imageurl).Take(5).ToList()
                                             }).ToList();

                    var productPackages = (from pp in context.Productpackages
                                           where pp.Isactive == true
                                           select new ProductPackagesViewModel()
                                           {
                                               Id = pp.Id,
                                               PackageName = pp.Packagename,
                                               Description = pp.Description,
                                               Buttontext = pp.Buttontext ?? "Ürünleri İncele",
                                               Buttonurl = pp.Buttonurl ?? "#",
                                               ProductCount = context.Packageproducts.Count(p => p.Packageid == pp.Id),
                                               ProductImages = (from pkgp in context.Packageproducts
                                                                join pi in context.Productimages on pkgp.Productid equals pi.Productid
                                                                where pkgp.Packageid == pp.Id
                                                                select pi.Imageurl).Take(3).ToList()
                                           }).ToList();


                    // ---------- RETURN BLOĞU (Değişiklik Yok) ----------
                    return new HomePageViewModel()
                    {
                        FirstSideProducts = firstSideProducts,
                        SecondSideProducts = secondSideProducts,
                        ThirdSideProducts = thirdSideProducts,
                        FourthSideProducts = fourthSideProducts,
                        homeSlider = homeSlider,
                        heroContent = heroContent,
                        ArticlesContent = articlecontent,
                        CompanyShowcase = companyShowcase,
                        FeaturedCompanies = featuredCompanies,
                        ProductPackages = productPackages,
                        FirstSideCategoryName = firstSideCategoryName,
                        SecondSideCategoryName = secondSideCategoryName,
                        ThirdSideCategoryName = thirdSideCategoryName,
                        FourthSideCategoryName = fourthSideCategoryName,
                    };
                }
            }
            catch (Exception ex)
            {
                // Hata loglaması
                Console.WriteLine($"GetHomePage Error: {ex.Message}\n{ex.StackTrace}");
                return null;
            }
        }
    }
}