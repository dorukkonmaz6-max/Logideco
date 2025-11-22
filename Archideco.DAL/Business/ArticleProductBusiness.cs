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
    public class ArticleProductBusiness : BaseBusiness<ArticleProductBusiness>
    {

        public List<object> GetArticleWithProducts(int articleId)
        {
            using var context = new ArchidecoDbContext();

            var articleWithProducts = context.Articles
                .Where(a => a.Id == articleId)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Category,
                    a.Thumbnailurl,
                    a.Imageurl,
                    a.Content,
                    a.Publishdate,
                    a.Updateddate,
                    a.Authorname,
                    a.Isactive,
                    a.Readtime,
                    Products = context.ArticleProducts
                        .Where(ap => ap.ArticleId == a.Id && ap.IsActive == true)
                        .Select(ap => new
                        {
                            ap.Id,
                            ap.ProductId,
                            ap.ButtonUrl,
                            ap.ButtonName,
                            ap.CreatedDate,
                            ProductDetails = context.Products
                                .Where(p => p.Id == ap.ProductId)
                                .Select(p => new
                                {
                                    p.Id,
                                    p.Productcode,
                                    p.Nameturkish,
                                    p.Nameenglish,
                                    p.Descriptionturkish,
                                    p.Descriptionenglish,
                                    p.Isactive,
                                    p.Minorder,
                                    p.Deliverytime,
                                    p.Isfeatured,
                                    // Tüm aktif resimler
                                    AllImages = context.Productimages
                                        .Where(img => img.Productid == p.Id && img.Isactive == true)
                                        .OrderBy(img => img.Imageorder)
                                        .Select(img => new
                                        {
                                            img.Imageurl,
                                            img.Imagename,
                                            img.Alttextturkish,
                                            img.Alttextenglish,
                                            img.Isprimary,
                                            img.Imageorder
                                        })
                                        .ToList()
                                })
                                .FirstOrDefault()
                        })
                        .ToList()
                })
                .ToList<object>();

            return articleWithProducts;
        }

        // Tüm article'ları ürünleriyle birlikte getir
        public List<object> GetAllArticlesWithProducts()
        {
            using var context = new ArchidecoDbContext();

            var articlesWithProducts = context.Articles
                .Where(a => a.Isactive == true)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Category,
                    a.Thumbnailurl,
                    a.Imageurl,
                    a.Publishdate,
                    a.Authorname,
                    a.Readtime,
                    Products = context.ArticleProducts
                        .Where(ap => ap.ArticleId == a.Id && ap.IsActive == true)
                        .Select(ap => new
                        {
                            ap.Id,
                            ap.ProductId,
                            ap.ButtonUrl,
                            ap.ButtonName,
                            ProductDetails = context.Products
                                .Where(p => p.Id == ap.ProductId && p.Isactive == true)
                                .Select(p => new
                                {
                                    p.Id,
                                    p.Productcode,
                                    p.Nameturkish,
                                    p.Nameenglish,
                                    // Primary image
                                    PrimaryImage = context.Productimages
                                        .Where(img => img.Productid == p.Id && img.Isprimary == true && img.Isactive == true)
                                        .Select(img => new
                                        {
                                            img.Imageurl,
                                            img.Alttextturkish,
                                            img.Alttextenglish
                                        })
                                        .FirstOrDefault()
                                })
                                .FirstOrDefault()
                        })
                        .ToList()
                })
                .ToList<object>();

            return articlesWithProducts;
        }

        // Article'a ürün ekle (aktiflik kontrolü yok)
        public bool AddProductToArticle(int articleId, int productId, string buttonUrl = null, string buttonName = null)
        {
            using var context = new ArchidecoDbContext();

            // Article var mı kontrol et
            var articleExists = context.Articles.Any(a => a.Id == articleId);
            if (!articleExists)
            {
                return false;
            }

            // Product var mı kontrol et (aktifliği artık kontrol etmiyoruz)
            var product = context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return false;
            }

            // Zaten eklenmiş mi kontrol et
            var existingEntry = context.ArticleProducts
                .FirstOrDefault(ap => ap.ArticleId == articleId && ap.ProductId == productId);

            if (existingEntry != null)
            {
                // Varsa aktif et ve güncelle
                existingEntry.IsActive = true;
                existingEntry.UpdateDate = DateTime.Now;
                if (!string.IsNullOrWhiteSpace(buttonUrl))
                    existingEntry.ButtonUrl = buttonUrl;
                if (!string.IsNullOrWhiteSpace(buttonName))
                    existingEntry.ButtonName = buttonName;
            }
            else
            {
                // Yoksa yeni ekle
                var articleProduct = new ArticleProduct
                {
                    ArticleId = articleId,
                    ProductId = productId,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    ButtonUrl = buttonUrl,
                    ButtonName = buttonName
                };
                context.ArticleProducts.Add(articleProduct);
            }

            context.SaveChanges();
            return true;
        }


        // Article'dan ürün çıkart (soft delete)
        public bool RemoveProductFromArticle(int articleId, int productId)
        {
            using var context = new ArchidecoDbContext();

            var articleProduct = context.ArticleProducts
                .FirstOrDefault(ap => ap.ArticleId == articleId && ap.ProductId == productId);

            if (articleProduct == null)
            {
                return false;
            }

            // Entity'yi attach et ve modified olarak işaretle
            context.Entry(articleProduct).State = EntityState.Modified;

            articleProduct.IsActive = false;
            articleProduct.UpdateDate = DateTime.Now;

            context.SaveChanges();
            return true;
        }

        // Article'dan ürün tamamen sil (hard delete)
        public bool DeleteProductFromArticle(int articleId, int productId)
        {
            using var context = new ArchidecoDbContext();

            var articleProduct = context.ArticleProducts
                .FirstOrDefault(ap => ap.ArticleId == articleId && ap.ProductId == productId);

            if (articleProduct == null)
            {
                return false;
            }

            context.ArticleProducts.Remove(articleProduct);
            context.SaveChanges();
            return true;
        }

        // Ürünün hangi article'larda kullanıldığını getir
        public List<object> GetArticlesByProduct(int productId)
        {
            using var context = new ArchidecoDbContext();

            var articles = context.ArticleProducts
                .Where(ap => ap.ProductId == productId && ap.IsActive == true)
                .Select(ap => new
                {
                    ap.Id,
                    ap.ButtonUrl,
                    ap.ButtonName,
                    Article = context.Articles
                        .Where(a => a.Id == ap.ArticleId)
                        .Select(a => new
                        {
                            a.Id,
                            a.Title,
                            a.Category,
                            a.Thumbnailurl,
                            a.Publishdate,
                            a.Authorname
                        })
                        .FirstOrDefault()
                })
                .ToList<object>();

            return articles;
        }

        public List<ArticleProductViewModel> GetProductsByArticleId(int articleId)
        {
            using var _context = new ArchidecoDbContext();

            var products = (from ap in _context.ArticleProducts
                            join p in _context.Products on ap.ProductId equals p.Id
                            join pi in _context.Productimages on p.Id equals pi.Productid into pics
                            where ap.ArticleId == articleId && ap.IsActive == true
                            select new ArticleProductViewModel
                            {
                                Id = p.Id,
                                ProductName = p.Nameturkish,
                                ProductDescription = p.Descriptionturkish,
                                // pics: eşleşen tüm ProductImage kayıtları
                                ProductImage = pics.OrderBy(x => x.Id).Select(x => x.Imageurl).FirstOrDefault()
                                               ?? "/images/default-product.jpg",
                                ButtonName = ap.ButtonName ?? "Detay",
                                ButtonUrl = ap.ButtonUrl ?? "#"
                            }).ToList();

            return products;
        }
    }
}