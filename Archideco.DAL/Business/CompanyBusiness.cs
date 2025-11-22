using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.DAL.Business
{
    public class CompanyBusiness : BaseBusiness<CompanyBusiness>
    {
        private readonly CompanyCatalogBusiness _catalogBusiness = new CompanyCatalogBusiness();
        private readonly CompanyVideoBusiness _videoBusiness = new CompanyVideoBusiness();
        private readonly CompanyArticleBusiness _articleBusiness = new CompanyArticleBusiness();
        private readonly ProductBusiness _productBusiness = new ProductBusiness();

        public bool DeleteCompanyWithRelations(int companyId)
        {
            using var context = new ArchidecoDbContext();


            var videos = context.Companyvideos.Where(v => v.Companyid == companyId).ToList();
            context.Companyvideos.RemoveRange(videos);

            var catalogs = context.Companycatalogs.Where(v => v.Companyid == companyId).ToList();
            context.Companycatalogs.RemoveRange(catalogs);

            var product = context.Products.FirstOrDefault(p => p.Id == companyId);
            if (product != null)
                context.Products.Remove(product);
            else
                return false;


            context.SaveChanges();
            return true;
        }
        public List<CompanyViewModel> GetAllCompaniesWithRelations()
        {
            try
            {
                using var context = new ArchidecoDbContext();

                return context.Companies
                    .Where(c => c.Isactive == true)
                    .Include(c => c.District)
                        .ThenInclude(d => d.City)
                            .ThenInclude(ci => ci.Country)
                    .Select(c => new CompanyViewModel
                    {
                        Id = c.Id,
                        Companyname = c.Companyname,
                        LogoUrl = c.Logourl,
                        CityName = c.District != null ? c.District.City.Name : null,
                        CountryName = c.District != null ? c.District.City.Country.Name : null,
                        CompanyAuthorized = c.Companyauthorized,
                        RegistrationDate = (DateTime)c.Registrationdate,
                        IsActive = (bool)c.Isactive,
                    })
                    .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public CompanyDetailViewModel GetCompanyDetailById(int companyId)
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {
                    var company = context.Companies
                        .Include(c => c.District)
                            .ThenInclude(d => d.City)
                        .FirstOrDefault(x => x.Id == companyId);

                    if (company == null)
                    {
                        return null;
                    }

                    var model = new CompanyDetailViewModel
                    {


                        CompanyName = company.Companyname,
                        CompanyLocation = company.District != null
                            ? $"{company.District?.Name} / {company.District?.City?.Name}"
                            : string.Empty,

                        CompanyId = company.Id,
                        CompanyDescriptionTurkish = company.Descriptionturkish,
                        CompanyDescriptionEnglish = company.Descriptionenglish,
                        CompanyTaxNumber = company.Taxnumber,
                        CompanyTradeTitle = company.Tradetitle,
                        CompanyProfessionGroup = company.Professiongroup,
                        CompanyLogoUrl = company.Logourl,
                        Origin = company.Origin,
                        CompanyAuthorized = company.Companyauthorized,
                        CompanyBannerUrl = company.Coverimgurl,
                        CompanyWebsiteUrl = company.Website,
                        CompanyAdress = company.Adress,
                        CompanyPhoneNumber = company.Phone,
                        CompanyFaxNumber = company.Fax,
                        Facebook = company.Facebook,
                        Instagram = company.Instagram,
                        Twitter = company.Twitter,
                        Lınkldn = company.LinkedIn,
                        Youtube = company.Youtube,

                        Products = _productBusiness.GetProductsByCompanyId(companyId),
                        CompanyCatalogs = _catalogBusiness.GetCatalogsByCompanyId(companyId),
                        CompanyVideos = _videoBusiness.GetVideosByCompanyId(companyId),
                        CompanyArticles = _articleBusiness.GetArticlesByCompanyId(companyId),
                    };

                    return model;
                }
            }
            catch (Exception ex)
            {
                // Hata loglama
                Console.WriteLine($"Firma detay getirme sırasında hata: {ex.Message}");
                throw;
            }
        }
        public string GetCompanyLogoByCompanyId(int id)
        {
            using var ctx = new ArchidecoDbContext();

            var company = ctx.Companies.FirstOrDefault(x => x.Id == id);

            if (company != null && !string.IsNullOrEmpty(company.Logourl))
            {
                return company.Logourl;
            }

            return "";
        }
    }
}
