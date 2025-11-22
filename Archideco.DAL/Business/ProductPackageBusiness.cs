using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Business
{
    public class ProductPackageBusiness : BaseBusiness<ProductPackageBusiness>
    {
        // Pakete ürün ekleme
        public bool AddProductToPackage(int packageId, int productId)
        {
            using var context = new ArchidecoDbContext();

            // Paketin var olup olmadığını kontrol et
            var package = context.Productpackages.FirstOrDefault(p => p.Id == packageId);
            if (package == null)
            {
                return false;
            }

            // Ürünün var olup olmadığını kontrol et
            var product = context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return false;
            }

            // Bu ürün zaten pakette var mı kontrol et
            var existingRelation = context.Packageproducts
                .FirstOrDefault(pp => pp.Packageid == packageId && pp.Productid == productId);

            if (existingRelation != null)
            {
                return false; // Zaten ekli
            }

            // Yeni ilişki oluştur
            var packageProduct = new Packageproduct
            {
                Packageid = packageId,
                Productid = productId,
                Createddate = DateTime.Now
            };

            context.Packageproducts.Add(packageProduct);
            context.SaveChanges();

            return true;
        }

        // Birden fazla ürünü pakete toplu ekleme
        public bool AddMultipleProductsToPackage(int packageId, List<int> productIds)
        {
            using var context = new ArchidecoDbContext();

            var package = context.Productpackages.FirstOrDefault(p => p.Id == packageId);
            if (package == null)
            {
                return false;
            }

            // Mevcut ilişkileri getir
            var existingProductIds = context.Packageproducts
                .Where(pp => pp.Packageid == packageId && pp.Productid != null)
                .Select(pp => pp.Productid.Value)
                .ToList();

            // Sadece yeni olanları ekle
            var newProductIds = productIds.Where(pid => !existingProductIds.Contains(pid)).ToList();

            foreach (var productId in newProductIds)
            {
                var product = context.Products.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    var packageProduct = new Packageproduct
                    {
                        Packageid = packageId,
                        Productid = productId,
                        Createddate = DateTime.Now
                    };
                    context.Packageproducts.Add(packageProduct);
                }
            }

            context.SaveChanges();
            return true;
        }

        // Paketteki ürünleri resimleriyle birlikte görüntüleme
        public List<Product> GetPackageProductsWithImages(int packageId)
        {
            using var context = new ArchidecoDbContext();

            var products = context.Packageproducts
                .AsNoTracking()
                .Where(pp => pp.Packageid == packageId && pp.Product != null)
                .Include(pp => pp.Product)
                    .ThenInclude(p => p.Productimages.Where(pi => pi.Isactive == true))
                .Include(pp => pp.Product.Brand)
                .Include(pp => pp.Product.Company)
                .Select(pp => pp.Product)
                .Distinct()
                .ToList();

            return products;
        }

        // Paketten ürün kaldırma
        public bool RemoveProductFromPackage(int packageId, int productId)
        {
            using var context = new ArchidecoDbContext();

            var packageProduct = context.Packageproducts
                .FirstOrDefault(pp => pp.Packageid == packageId && pp.Productid == productId);

            if (packageProduct == null)
            {
                return false;
            }

            context.Packageproducts.Remove(packageProduct);
            context.SaveChanges();

            return true;
        }

        // Paketteki tüm ürünleri kaldırma
        public bool RemoveAllProductsFromPackage(int packageId)
        {
            using var context = new ArchidecoDbContext();

            var packageProducts = context.Packageproducts
                .Where(pp => pp.Packageid == packageId)
                .ToList();

            if (!packageProducts.Any())
            {
                return false;
            }

            context.Packageproducts.RemoveRange(packageProducts);
            context.SaveChanges();

            return true;
        }

        // Paketin detaylı bilgilerini ürünleriyle birlikte getirme
        public Productpackage GetPackageDetailWithProducts(int packageId)
        {
            using var context = new ArchidecoDbContext();

            var package = context.Productpackages
                .AsNoTracking()
                .Where(p => p.Id == packageId)
                .Include(p => p.Packageproducts)
                    .ThenInclude(pp => pp.Product)
                        .ThenInclude(p => p.Productimages.Where(pi => pi.Isactive == true))
                .FirstOrDefault();

            // Döngüsel referansları tamamen temizle
            if (package != null && package.Packageproducts != null)
            {
                foreach (var packageProduct in package.Packageproducts)
                {
                    packageProduct.Package = null;

                    if (packageProduct.Product != null)
                    {
                        packageProduct.Product.Packageproducts = null;
                        packageProduct.Product.Brand = null;
                        packageProduct.Product.Collection = null;
                        packageProduct.Product.Company = null;
                        packageProduct.Product.Featuredproductsdecoration = null;
                        packageProduct.Product.Featuredproductsfurniture = null;
                        packageProduct.Product.Featuredproductslighting = null;
                        packageProduct.Product.Productdocuments = null;
                        packageProduct.Product.Productproperties = null;
                        packageProduct.Product.Productvideos = null;
                        packageProduct.Product.Showcaseproducts = null;

                        // Resimlerdeki döngüsel referansları temizle
                        if (packageProduct.Product.Productimages != null)
                        {
                            foreach (var image in packageProduct.Product.Productimages)
                            {
                                image.Product = null;
                            }
                        }
                    }
                }
            }

            return package;
        }

        // Tüm aktif paketleri ürünleriyle birlikte getirme
        public List<Productpackage> GetAllActivePackagesWithProducts()
        {
            using var context = new ArchidecoDbContext();

            var packages = context.Productpackages
                .AsNoTracking()
                .Where(p => p.Isactive == true)
                .Include(p => p.Packageproducts)
                    .ThenInclude(pp => pp.Product)
                        .ThenInclude(p => p.Productimages.Where(pi => pi.Isactive == true))
                .OrderBy(p => p.Displayorder)
                .ToList();

            // Döngüsel referansları temizle
            foreach (var package in packages)
            {
                if (package.Packageproducts != null)
                {
                    foreach (var packageProduct in package.Packageproducts)
                    {
                        packageProduct.Package = null;

                        if (packageProduct.Product != null)
                        {
                            packageProduct.Product.Packageproducts = null;
                            packageProduct.Product.Brand = null;
                            packageProduct.Product.Collection = null;
                            packageProduct.Product.Company = null;
                            packageProduct.Product.Featuredproductsdecoration = null;
                            packageProduct.Product.Featuredproductsfurniture = null;
                            packageProduct.Product.Featuredproductslighting = null;
                            packageProduct.Product.Productdocuments = null;
                            packageProduct.Product.Productproperties = null;
                            packageProduct.Product.Productvideos = null;
                            packageProduct.Product.Showcaseproducts = null;

                            if (packageProduct.Product.Productimages != null)
                            {
                                foreach (var image in packageProduct.Product.Productimages)
                                {
                                    image.Product = null;
                                }
                            }
                        }
                    }
                }
            }

            return packages;
        }

        // Tüm paketleri getirme (aktif/pasif)
        public List<Productpackage> GetAllPackages()
        {
            using var context = new ArchidecoDbContext();

            var packages = context.Productpackages
                .AsNoTracking()
                .OrderBy(p => p.Displayorder)
                .ToList();

            return packages;
        }

        // Bir ürünün hangi paketlerde olduğunu getirme
        public List<Productpackage> GetPackagesByProductId(int productId)
        {
            using var context = new ArchidecoDbContext();

            var packages = context.Packageproducts
                .AsNoTracking()
                .Where(pp => pp.Productid == productId)
                .Include(pp => pp.Package)
                .Select(pp => pp.Package)
                .Where(p => p != null)
                .ToList();

            return packages;
        }

        // Paketteki ürün sayısını getirme
        public int GetProductCountInPackage(int packageId)
        {
            using var context = new ArchidecoDbContext();

            var count = context.Packageproducts
                .AsNoTracking()
                .Count(pp => pp.Packageid == packageId);

            return count;
        }

        // Paketteki tüm ilişkileri getirme - Sadece ürün resimleriyle
        public List<Packageproduct> GetPackageProductRelations(int packageId)
        {
            using var context = new ArchidecoDbContext();

            var relations = context.Packageproducts
                .AsNoTracking()
                .Where(pp => pp.Packageid == packageId)
                .Include(pp => pp.Product)
                    .ThenInclude(p => p.Productimages.Where(pi => pi.Isactive == true))
                .ToList();

            // Döngüsel referansları temizle
            foreach (var relation in relations)
            {
                relation.Package = null;

                if (relation.Product != null)
                {
                    relation.Product.Packageproducts = null;
                    relation.Product.Brand = null;
                    relation.Product.Collection = null;
                    relation.Product.Company = null;
                    relation.Product.Featuredproductsdecoration = null;
                    relation.Product.Featuredproductsfurniture = null;
                    relation.Product.Featuredproductslighting = null;
                    relation.Product.Productdocuments = null;
                    relation.Product.Productproperties = null;
                    relation.Product.Productvideos = null;
                    relation.Product.Showcaseproducts = null;

                    // Resimlerdeki döngüsel referansı temizle
                    if (relation.Product.Productimages != null)
                    {
                        foreach (var image in relation.Product.Productimages)
                        {
                            image.Product = null;
                        }
                    }
                }
            }

            return relations;
        }

        // Paket oluşturma
        public int CreatePackage(Productpackage package)
        {
            using var context = new ArchidecoDbContext();

            package.Createddate = DateTime.Now;
            package.Updateddate = DateTime.Now;

            context.Productpackages.Add(package);
            context.SaveChanges();

            return package.Id;
        }

        // Paket güncelleme
        public bool UpdatePackage(Productpackage package)
        {
            using var context = new ArchidecoDbContext();

            var existingPackage = context.Productpackages.FirstOrDefault(p => p.Id == package.Id);
            if (existingPackage == null)
            {
                return false;
            }

            existingPackage.Packagename = package.Packagename;
            existingPackage.Description = package.Description;
            existingPackage.Buttontext = package.Buttontext;
            existingPackage.Buttonurl = package.Buttonurl;
            existingPackage.Displayorder = package.Displayorder;
            existingPackage.Isactive = package.Isactive;
            existingPackage.Updateddate = DateTime.Now;

            context.SaveChanges();
            return true;
        }

        // Paket silme
        public bool DeletePackage(int packageId)
        {
            using var context = new ArchidecoDbContext();

            // Önce ilişkileri sil
            var packageProducts = context.Packageproducts
                .Where(pp => pp.Packageid == packageId)
                .ToList();

            context.Packageproducts.RemoveRange(packageProducts);

            // Sonra paketi sil
            var package = context.Productpackages.FirstOrDefault(p => p.Id == packageId);
            if (package == null)
            {
                return false;
            }

            context.Productpackages.Remove(package);
            context.SaveChanges();

            return true;
        }

        // YENİ METOD: ViewModel ile paketin detaylı bilgilerini getirme
        public ProductPackagesViewModel GetPackageDetailsViewModel(int packageId)
        {
            using var context = new ArchidecoDbContext();

            var package = context.Productpackages
                .AsNoTracking()
                .Where(p => p.Id == packageId)
                .Include(p => p.Packageproducts)
                    .ThenInclude(pp => pp.Product)
                        .ThenInclude(p => p.Productimages.Where(pi => pi.Isactive == true))
                .Include(p => p.Packageproducts)
                    .ThenInclude(pp => pp.Product)
                        .ThenInclude(p => p.Brand)
                .Include(p => p.Packageproducts)
                    .ThenInclude(pp => pp.Product)
                        .ThenInclude(p => p.Company)
                .FirstOrDefault();

            if (package == null)
            {
                return null;
            }

            var viewModel = new ProductPackagesViewModel
            {
                Id = package.Id,
                PackageName = package.Packagename,
                Description = package.Description,
                Buttontext = package.Buttontext,
                Buttonurl = package.Buttonurl,
                ProductCount = package.Packageproducts?.Count ?? 0,
                Products = package.Packageproducts?
                    .Where(pp => pp.Product != null)
                    .Select(pp => new ProductViewModel
                    {
                        Id = pp.Product.Id,
                        NameTurkish = pp.Product.Nameturkish,
                        CompanyName = pp.Product.Company?.Companyname,
                        BrandName = pp.Product.Brand?.Brandname,
                        DescriptionTurkish = pp.Product.Descriptionturkish,
                        ImageUrl = pp.Product.Productimages?
                            .FirstOrDefault(img => img.Isprimary == true)?.Imageurl,
                        IsFeatured = pp.Product.Isfeatured ?? false,
                        ProductImages = pp.Product.Productimages?
                            .Where(img => img.Isactive == true)
                            .OrderBy(img => img.Imageorder)
                            .Select(img => new ProductImageViewModel
                            {
                                Id = img.Id,
                                ImageUrl = img.Imageurl,
                                ImageName = img.Imagename,
                                IsPrimary = img.Isprimary,
                                AltTextTurkish = img.Alttextturkish,
                                AltTextEnglish = img.Alttextenglish,
                                ImageOrder = img.Imageorder
                            }).ToList()
                    }).ToList(),
                ProductImages = package.Packageproducts?
                    .Where(pp => pp.Product != null && pp.Product.Productimages != null)
                    .SelectMany(pp => pp.Product.Productimages)
                    .Where(img => img.Isactive == true)
                    .Select(img => img.Imageurl)
                    .Distinct()
                    .Take(5)
                    .ToList()
            };

            return viewModel;
        }
    }
}