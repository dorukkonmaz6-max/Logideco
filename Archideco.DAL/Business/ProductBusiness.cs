using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.DAL.Business
{
    public class ProductBusiness : BaseBusiness<ProductBusiness>
    {
        public ProductDetailViewModel GetProductDetail(int productId)
        {
            using var context = new ArchidecoDbContext();

            var productData = context.Products
                .Where(p => p.Id == productId)
                .Include(p => p.Brand)
                .Include(p => p.Company)

                    .ThenInclude(c => c.District)
                    .ThenInclude(d => d.City)
                    .ThenInclude(ci => ci.Country)

                .Select(p => new
                {
                    Product = p,
                    ProductImages = p.Productimages.Where(pi => pi.Isactive == true).ToList(),
                    ProductDocuments = p.Productdocuments.Where(pd => pd.Isactive == true).ToList(),
                    ProductProperties = p.Productproperties.Where(pp => pp.Isactive == true).ToList(),
                    ProductVideos = p.Productvideos.Where(pv => pv.Isactive == true).ToList(),
                    Companys = p.Company,
                    MinOrder = p.Minorder,
                    DeliveryTime = p.Deliverytime
                })
                .FirstOrDefault();

            if (productData == null)
            {
                return null;
            }

            return new ProductDetailViewModel
            {
                Product = productData.Product,
                ProductImages = productData.ProductImages,
                ProductDocuments = productData.ProductDocuments,
                ProductProperties = productData.ProductProperties,
                ProductVideos = productData.ProductVideos,
                Companys = productData.Companys,
                MinOrder = productData.MinOrder ?? 0,
                DeliveryTime = productData.DeliveryTime ?? 0
            };
        }


        public bool DeleteProductById(int productId)
        {
            using var context = new ArchidecoDbContext();

            var product = context.Products.FirstOrDefault(p => p.Id == productId);

            if (product == null)
            {
                return false;
            }

            var images = context.Productimages.Where(x => x.Productid == productId).ToList();
            var categories = context.Productcategories.Where(x => x.ProductId == productId).ToList();
            var options = context.Productoptions.Where(x => x.ProductId == productId).ToList();
            var videos = context.Productvideos.Where(x => x.Productid == productId).ToList();
            var catalogs = context.Productdocuments.Where(x => x.Productid == productId).ToList();
            var documents = context.Productdocuments.Where(x => x.Productid == productId).ToList();

            context.Productimages.RemoveRange(images);
            context.Productcategories.RemoveRange(categories);
            context.Productoptions.RemoveRange(options);
            context.Productvideos.RemoveRange(videos);
            context.Productdocuments.RemoveRange(catalogs);
            context.Productdocuments.RemoveRange(documents);
 
            context.Products.Remove(product);

            context.SaveChanges();

            return true;
        }



        public List<ProductViewModel> GetProductsByCompanyId(int companyId)
        {
            using var context = new ArchidecoDbContext();

            var products = context.Products
                .Where(p => p.Companyid == companyId && p.Isactive == true)
                .Include(p => p.Brand)
                .Include(p => p.Productimages)
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    NameTurkish = p.Nameturkish,
                    DescriptionTurkish = p.Descriptionturkish,
                    ImageUrl = p.Productimages
                        .Select(img => img.Imageurl)
                        .FirstOrDefault()
                })
                .ToList();

            return products;
        }

        public bool DeleteProductWithRelations(int productId)
        {
            using var context = new ArchidecoDbContext();


            var videos = context.Productvideos.Where(v => v.Productid == productId).ToList();
            context.Productvideos.RemoveRange(videos);


            var properties = context.Productproperties.Where(p => p.Productid == productId).ToList();
            context.Productproperties.RemoveRange(properties);

    
            var options = context.Productoptions.Where(o => o.ProductId == productId).ToList();
            context.Productoptions.RemoveRange(options);


            var images = context.Productimages.Where(i => i.Productid == productId).ToList();
            context.Productimages.RemoveRange(images);

         
            var documents = context.Productdocuments.Where(d => d.Productid == productId).ToList();
            context.Productdocuments.RemoveRange(documents);

            var categories = context.Productcategories.Where(pc => pc.ProductId == productId).ToList();
            context.Productcategories.RemoveRange(categories);


            var product = context.Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
                context.Products.Remove(product);
            else
                return false;

 
            context.SaveChanges();
            return true;
        }
        public List<ProductDetailViewModel> GetAllProductDetails()
        {
            using var context = new ArchidecoDbContext();

            var list = context.Products
                .AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.Company)
                    .ThenInclude(c => c.District)
                        .ThenInclude(d => d.City)
                            .ThenInclude(ci => ci.Country)
                .Select(p => new ProductDetailViewModel
                {
                    Product = p,
                    ProductImages = p.Productimages.Where(pi => pi.Isactive == true).ToList(),
                    ProductDocuments = p.Productdocuments.Where(pd => pd.Isactive == true).ToList(),
                    ProductProperties = p.Productproperties.Where(pp => pp.Isactive == true).ToList(),
                    ProductVideos = p.Productvideos.Where(pv => pv.Isactive == true).ToList(),
                    Companys = p.Company,
                    MinOrder = p.Minorder ?? 0,
                    DeliveryTime = p.Deliverytime ?? 0
                })
                .ToList();

            return list;
        }
        public List<Product> GetAllActiveProductsWithImages()
        {
            using var context = new ArchidecoDbContext();
            var products = context.Products
                .AsNoTracking()
                .Include(p => p.Productimages)
                .Where(p => p.Isactive == true)
                .OrderBy(p => p.Nameturkish)
                .ToList();

            return products;
        }

        /// <summary>
        /// Belirtilen firma ID'sine ait, en son eklenen 4 aktif ürünün detaylarını getirir.
        /// </summary>
        /// <param name="companyId">Ürünlerinin getirileceği firmanın ID'si.</param>
        /// <returns>Ürün detaylarının bulunduğu bir liste.</returns>
        public async Task<List<ProductDetailViewModel>> GetLatestProductsByCompanyAsync(int companyId)
        {
            using var context = new ArchidecoDbContext();

            var productDetails = await context.Products
                .Where(p => p.Companyid == companyId && p.Isactive == true)
                .OrderByDescending(p => p.Createddate ?? DateTime.MinValue)
                .Take(4)
                // İlişkili verileri önceden yükle
                .Include(p => p.Productimages.Where(pi => pi.Isactive == true))
                .Include(p => p.Productdocuments.Where(pd => pd.Isactive == true))
                .Include(p => p.Productproperties.Where(pp => pp.Isactive == true))
                .Include(p => p.Productvideos.Where(pv => pv.Isactive == true))
                .Include(p => p.Company)
                .Select(p => new ProductDetailViewModel
                {
                    Product = p,
                    ProductImages = p.Productimages.ToList(),
                    ProductDocuments = p.Productdocuments.ToList(),
                    ProductProperties = p.Productproperties.ToList(),
                    ProductVideos = p.Productvideos.ToList(),
                    Companys = p.Company,
                    MinOrder = p.Minorder ?? 0,
                    DeliveryTime = p.Deliverytime ?? 0
                })
                .ToListAsync();

            return productDetails;
        }

    }
}