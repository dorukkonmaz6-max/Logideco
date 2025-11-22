using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;      // DbContext için eklendi
using Archideco.DAL.Entities;     // Entity'ler için eklendi
using Microsoft.EntityFrameworkCore; // LINQ metotları (Any, FirstOrDefault, vb.) için eklendi
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Business
{
    public class UserListBusiness : BaseBusiness<UserListBusiness>
    {
        /// <summary>
        /// Bir kullanıcının belirlediği bir listeye ürün ekler.
        /// Liste yoksa oluşturur.
        /// </summary>
        /// <param name="userId">Siteuser tablosundaki kullanıcı ID'si</param>
        /// <param name="productId">Product tablosundaki ürün ID'si</param>
        /// <param name="listName">Kullanıcının listesinin adı (örn: "Favorilerim")</param>
        /// <returns>İşlem başarılıysa true, değilse false</returns>
        public bool AddProductToUserList(int userId, int productId, string listName)
        {
            using (var context = new ArchidecoDbContext())
            {
                try
                {
                    // 1. Girdileri doğrula (Kullanıcı ve Ürün veritabanında var mı?)
                    var userExists = context.Siteusers.Any(u => u.Id == userId);
                    var productExists = context.Products.Any(p => p.Id == productId);

                    if (!userExists || !productExists)
                    {
                        // Kullanıcı veya ürün bulunamadı.
                        return false;
                    }

                    // 2. Kullanıcının bu isimde bir listesi var mı kontrol et
                    var userList = context.UserLists
                        .FirstOrDefault(ul => ul.UserId == userId && ul.ListName == listName);

                    // 3. Liste yoksa, yeni bir liste oluştur
                    if (userList == null)
                    {
                        userList = new UserList
                        {
                            UserId = userId,
                            ListName = listName,
                            CreatedDate = TimeOnly.FromDateTime(DateTime.Now)
                        };
                        context.UserLists.Add(userList);
                        context.SaveChanges();
                    }

                    // 4. Ürünün bu listede zaten olup olmadığını kontrol et
                    var alreadyInList = context.UserListProducts
                        .Any(ulp => ulp.UserListId == userList.Id && ulp.ProductId == productId);

                    if (alreadyInList)
                    {
                        // Ürün zaten listede, tekrar ekleme yapma
                        return false; // ❌ true yerine false döndürüyoruz
                    }

                    // 5. Ürünü listeye ekle (UserListProduct tablosuna kayıt at)
                    var newListProduct = new UserListProduct
                    {
                        UserListId = userList.Id,
                        ProductId = productId,
                        AddedDate = DateTime.Now
                    };

                    context.UserListProducts.Add(newListProduct);
                    context.SaveChanges();

                    return true;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Bir kullanıcının belirli bir listesindeki tüm ürünleri getiren LINQ sorgusu.
        /// (Siteuser, UserList, UserListProduct, Product tablolarını join eder)
        /// </summary>
        /// <param name="userId">Kullanıcı ID'si</param>
        /// <param name="listName">Listenin adı</param>
        /// <returns>Ürün listesi</returns>
        public List<Product> GetProductsInUserList(int userId, string listName)
        {
            using (var context = new ArchidecoDbContext())
            {
                // 4 tabloyu birleştiren (join) LINQ sorgusu
                var query = from user in context.Siteusers
                            join list in context.UserLists on user.Id equals list.UserId
                            join listProduct in context.UserListProducts on list.Id equals listProduct.UserListId
                            join product in context.Products on listProduct.ProductId equals product.Id
                            where user.Id == userId && list.ListName == listName
                            select product; // Sadece ürünleri seçiyoruz

                return query.ToList();
            }
        }
        public bool RemoveProductFromUserList(int userId, int productId, string listName)
        {
            using (var context = new ArchidecoDbContext())
            {
                try
                {
                    // 1. Kullanıcının bu isimdeki listesi var mı?
                    var userList = context.UserLists
                        .FirstOrDefault(ul => ul.UserId == userId && ul.ListName == listName);

                    if (userList == null)
                    {
                        // Liste yoksa silinecek ürün de yok demektir
                        return false;
                    }

                    // 2. Ürünün listede olup olmadığını kontrol et
                    var listProduct = context.UserListProducts
                        .FirstOrDefault(ulp => ulp.UserListId == userList.Id && ulp.ProductId == productId);

                    if (listProduct == null)
                    {
                        // Ürün listede yok, silme işlemi gerekli değil
                        return false;
                    }

                    // 3. Ürünü sil
                    context.UserListProducts.Remove(listProduct);

                    // 4. Değişiklikleri kaydet
                    context.SaveChanges();

                    return true;
                }
                catch (Exception)
                {
                    throw;
                }

            }        }
        public bool UpdateProductInUserList(int userId, int listId, string newListName, int? oldProductId = null, int? newProductId = null)
        {
            using var context = new ArchidecoDbContext();

            // 1. Kullanıcının listesi var mı?
            var userList = context.UserLists.FirstOrDefault(ul => ul.Id == listId && ul.UserId == userId);
            if (userList == null)
                return false;

            // 2. Listenin adını güncelle
            userList.ListName = newListName;

            // 3. Ürün güncellemesi yapılacaksa
            if (oldProductId.HasValue && newProductId.HasValue)
            {
                var listProduct = context.UserListProducts.FirstOrDefault(ulp => ulp.UserListId == listId && ulp.ProductId == oldProductId.Value);

                if (listProduct == null)
                {
                    // Eski ürün yoksa yeni ürünü ekle
                    listProduct = new UserListProduct
                    {
                        UserListId = listId,
                        ProductId = newProductId.Value,
                        AddedDate = DateTime.Now
                    };
                    context.UserListProducts.Add(listProduct);
                }
                else
                {
                    // Eski ürün varsa güncelle
                    listProduct.ProductId = newProductId.Value;
                    listProduct.AddedDate = DateTime.Now;
                }
            }

            context.SaveChanges();
            return true;
        }
        public List<object> GetAllUserLists(int userId)
        {
            using var context = new ArchidecoDbContext();

            var userLists = context.UserLists
                .Where(ul => ul.UserId == userId)
                .Select(ul => new
                {
                    ul.Id,
                    ul.ListName,
                    Products = context.UserListProducts
                        .Where(ulp => ulp.UserListId == ul.Id)
                        .Select(ulp => new
                        {
                            ulp.Id,
                            ulp.ProductId,
                            ulp.AddedDate,
                            ProductDetails = context.Products
                                .Where(p => p.Id == ulp.ProductId)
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

                                    // 🔹 Tüm aktif resimler
                                    AllImages = context.Productimages
                                        .Where(img => img.Productid == p.Id && img.Isactive == true)
                                        .OrderBy(img => img.Imageorder) // varsa sıralama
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

            return userLists;
        }
        public bool DeleteUserList(int userId, string listName)
        {
            using (var context = new ArchidecoDbContext())
            {
                try
                {
                    // 1. Kullanıcının bu isimdeki listesi var mı?
                    var userList = context.UserLists
                        .FirstOrDefault(ul => ul.UserId == userId && ul.ListName == listName);

                    if (userList == null)
                    {
                        // Liste yoksa silinemez
                        return false;
                    }

                    // 2. Önce listedeki tüm ürünleri sil (UserListProducts)
                    var listProducts = context.UserListProducts
                        .Where(ulp => ulp.UserListId == userList.Id)
                        .ToList();

                    if (listProducts.Any())
                    {
                        context.UserListProducts.RemoveRange(listProducts);
                    }

                    // 3. Listeyi sil
                    context.UserLists.Remove(userList);

                    // 4. Değişiklikleri kaydet
                    context.SaveChanges();

                    return true;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
        public bool CreateUserList(int userId, string listName)
        {
            using (var context = new ArchidecoDbContext())
            {
                try
                {
                    // 1. Kullanıcı var mı kontrol et
                    var userExists = context.Siteusers.Any(u => u.Id == userId);
                    if (!userExists)
                    {
                        // Kullanıcı bulunamadı
                        return false;
                    }

                    // 2. Aynı isimde liste var mı kontrol et
                    var listExists = context.UserLists
                        .Any(ul => ul.UserId == userId && ul.ListName == listName);

                    if (listExists)
                    {
                        // Aynı isimde liste zaten var
                        return false;
                    }

                    // 3. Yeni liste oluştur
                    var newList = new UserList
                    {
                        UserId = userId,
                        ListName = listName,
                        CreatedDate = TimeOnly.FromDateTime(DateTime.Now)
                    };

                    context.UserLists.Add(newList);
                    context.SaveChanges();

                    return true;
                }
                catch (Exception)
                {
                    throw;
                }
            }




        }  }
}