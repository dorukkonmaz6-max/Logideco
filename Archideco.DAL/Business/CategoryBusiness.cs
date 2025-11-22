using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Archideco.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Archideco.DAL.Business
{
    public class CategoryBusiness : BaseBusiness<CategoryBusiness>
    {
        public CategoryDetailViewModel GetCategoryDetail(int _categoryid, List<int> selectedCompanyIds = null, List<int> selectedOptionIds = null, List<int> selectedBrandIds = null)
        {
            using (var context = new ArchidecoDbContext())
            {
                var categoryViewModel = new CategoryDetailViewModel();

                var productQuery = from p in context.Products
                                   join c in context.Companies on p.Companyid equals c.Id
                                   join pc in context.Productcategories on p.Id equals pc.ProductId
                                   where pc.CategoryId == _categoryid
                                   select new { p, c };

                if (selectedCompanyIds != null && selectedCompanyIds.Any())
                {
                    productQuery = productQuery.Where(x => selectedCompanyIds.Contains(x.c.Id));
                }


                if (selectedOptionIds != null && selectedOptionIds.Any())
                {
                    productQuery = productQuery.Where(x =>
                        context.Productoptions.Any(po => po.ProductId == x.p.Id && selectedOptionIds.Contains(po.OptionId)));
                }

                var productList = productQuery.Select(x => new ProductViewModel()
                {
                    Id = x.p.Id,
                    CompanyName = x.c.Companyname,
                    ImageUrl = context.Productimages
                        .Where(img => img.Productid == x.p.Id)
                        .Select(img => img.Imageurl)
                        .FirstOrDefault() ?? "default-image.jpg",
                    NameTurkish = x.p.Nameturkish
                }).ToList();

                var companies = (from c in context.Companies
                                 join p in context.Products on c.Id equals p.Companyid
                                 join pc in context.Productcategories on p.Id equals pc.ProductId
                                 where pc.CategoryId == _categoryid
                                 select c)
                                 .Distinct()
                                 .ToList();

                var brands = (from b in context.Brands
                              join p in context.Products on b.Id equals p.Brandid
                              join pc in context.Productcategories on p.Id equals pc.ProductId
                              where pc.CategoryId == _categoryid
                              select b)
                              .Distinct()
                              .ToList();

                var optionGroups = (from og in context.Optiongroups
                                    join o in context.Options on og.Id equals o.Optiongroupid
                                    join po in context.Productoptions on o.Id equals po.OptionId
                                    join pc in context.Productcategories on po.ProductId equals pc.ProductId
                                    where pc.CategoryId == _categoryid
                                    select og)
                                    .Distinct()
                                    .ToList();

                var mainCategories = context.Categories.Where(c => c.Maincategoryid == 0).ToList();
                var subcategories = context.Categories.Where(c => c.Maincategoryid == _categoryid).ToList();
                var selectedCategory = context.Categories.FirstOrDefault(c => c.Id == _categoryid);

                categoryViewModel.mainCategories = mainCategories;
                categoryViewModel.subcategories = subcategories;
                categoryViewModel.SelectedCategory = selectedCategory;
                categoryViewModel.products = productList;
                categoryViewModel.Brands = brands;
                categoryViewModel.Optiongroup = optionGroups;
                categoryViewModel.Companies = companies;

                return categoryViewModel;
            }
        }
        public CategoryDetailViewModel GetMainCategoryWithAllProducts(int mainCategoryId, List<int> selectedBrandIds = null, List<int> selectedOptionIds = null)
        {
            using (var context = new ArchidecoDbContext())
            {
                var categoryViewModel = new CategoryDetailViewModel();

                var subCategoryIds = context.Categories
                    .Where(c => c.Maincategoryid == mainCategoryId)
                    .Select(c => c.Id)
                    .ToList();

                var productQuery = from p in context.Products
                                   join b in context.Brands on p.Brandid equals b.Id
                                   join pc in context.Productcategories on p.Id equals pc.ProductId
                                   where pc.CategoryId != null && subCategoryIds.Contains(pc.CategoryId.Value)
                                   select new { p, b };

                if (selectedBrandIds != null && selectedBrandIds.Any())
                {
                    productQuery = productQuery.Where(x => selectedBrandIds.Contains(x.b.Id));
                }

                if (selectedOptionIds != null && selectedOptionIds.Any())
                {
                    productQuery = productQuery.Where(x =>
                        context.Productoptions.Any(po => po.ProductId == x.p.Id && selectedOptionIds.Contains(po.OptionId)));
                }

                var productList = productQuery.Select(x => new ProductViewModel()
                {
                    Id = x.p.Id,
                    IsFeatured = (bool)x.p.Isfeatured,
                    BrandName = x.b.Brandname,
                    ImageUrl = context.Productimages
                        .Where(img => img.Productid == x.p.Id)
                        .Select(img => img.Imageurl)
                        .FirstOrDefault() ?? "default-image.jpg",
                    NameTurkish = x.p.Nameturkish
                }).ToList();


                var companies = (from c in context.Companies
                                 join p in context.Products on c.Id equals p.Companyid
                                 join pc in context.Productcategories on p.Id equals pc.ProductId
                                 where pc.CategoryId != null && subCategoryIds.Contains(pc.CategoryId.Value)
                                 select c)
                                 .Distinct()
                                 .ToList();

                var brands = (from b in context.Brands
                              join p in context.Products on b.Id equals p.Brandid
                              join pc in context.Productcategories on p.Id equals pc.ProductId
                              where pc.CategoryId != null && subCategoryIds.Contains(pc.CategoryId.Value)
                              select b).Distinct().ToList();

                var optionGroups = (from og in context.Optiongroups
                                    join o in context.Options on og.Id equals o.Optiongroupid
                                    join po in context.Productoptions on o.Id equals po.OptionId
                                    join pc in context.Productcategories on po.ProductId equals pc.ProductId
                                    where pc.CategoryId != null && subCategoryIds.Contains(pc.CategoryId.Value)
                                    select og).Distinct().ToList();

                var selectedCategory = context.Categories.FirstOrDefault(c => c.Id == mainCategoryId);
                var mainCategories = context.Categories.Where(c => c.Maincategoryid.HasValue == false || c.Maincategoryid == 0).ToList();
                var subcategories = context.Categories.Where(c => c.Maincategoryid.HasValue && c.Maincategoryid.Value == mainCategoryId).ToList();

                categoryViewModel.mainCategories = mainCategories;
                categoryViewModel.subcategories = subcategories;
                categoryViewModel.SelectedCategory = selectedCategory;
                categoryViewModel.products = productList;
                categoryViewModel.Brands = brands;
                categoryViewModel.Optiongroup = optionGroups;
                categoryViewModel.Companies = companies; // burası eklendi

                return categoryViewModel;
            }
        }


        public List<Category> GetMainCategories()
        {
            try
            {
                using (var context = new ArchidecoDbContext())
                {

                    var mainCategories = context.Categories
                        .Where(c => c.Maincategoryid == 0 || c.Maincategoryid == null)
                        .OrderBy(c => c.Nameturkish)
                        .ToList();

                    return mainCategories;
                }
            }
            catch (Exception ex)
            {

                return new List<Category>();
            }
        }
    }
}