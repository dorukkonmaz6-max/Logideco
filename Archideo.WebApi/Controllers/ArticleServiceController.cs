using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using Newtonsoft.Json;
using System.Runtime.Intrinsics.X86;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ArticleServiceController : ControllerBase
    {
        ArticleBusiness articleBusiness = ArticleBusiness.Instance;
        ArticleProductBusiness productBusiness = ArticleProductBusiness.Instance;
        public class ToggleActiveRequest
        {
            public int Id { get; set; }
            public bool IsActive { get; set; }
        }

        [HttpPost("ToggleArticleActive")]
        public string ToggleArticleActive([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idParam = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                var isActiveParam = _parameters.FirstOrDefault(x => x.Key == "_isActive")?.Value;

                if (string.IsNullOrEmpty(idParam) || string.IsNullOrEmpty(isActiveParam))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Eksik parametre gönderildi.",
                        Status = false
                    });
                }

                int id = Convert.ToInt32(idParam);
                bool isActive = Convert.ToBoolean(isActiveParam);

                var article = articleBusiness.Get<Article>(id);

                if (article == null || article.Id <= 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Makale bulunamadı.",
                        Status = false
                    });
                }

                if (isActive)
                {
                    var activeCount = articleBusiness.GetAll<Article>().Count(a => a.Isactive == true);

                    if (activeCount >= 8)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "En fazla 8 makale aktif olabilir.",
                            Status = false
                        });
                    }
                }

                article.Isactive = isActive;
                article.Updateddate = DateTime.Now;

                var updated = articleBusiness.Update<Article>(article);

                if (updated != null && updated.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Makale aktiflik durumu başarıyla güncellendi.",
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 500,
                        Message = "Aktiflik durumu güncelleme sırasında hata oluştu.",
                        Status = false
                    });
                }
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Beklenmeyen hata oluştu.",
                    Status = false
                });
            }
        }

        /// <summary>
        /// Makale ekleme işlemi yapar
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("ArticleAdd")]
        public string ArticleAdd(List<ServiceParameterObject> _parameters)
        {
            try
            {
                // Parametrelerdeki * işaretlerini _ ile değiştirin
                var title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                var category = _parameters.FirstOrDefault(x => x.Key == "_category")?.Value;
                var thumbnailUrl = _parameters.FirstOrDefault(x => x.Key == "_thumbnailUrl")?.Value;
                var imageUrl = _parameters.FirstOrDefault(x => x.Key == "_imageUrl")?.Value;
                var content = _parameters.FirstOrDefault(x => x.Key == "_content")?.Value;
                var authorName = _parameters.FirstOrDefault(x => x.Key == "_authorName")?.Value;
                var readTime = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_readTime")?.Value);

                var article = new Article()
                {
                    Title = title,
                    Category = category,
                    Thumbnailurl = thumbnailUrl,
                    Imageurl = imageUrl,
                    Content = content,
                    Authorname = authorName,
                    Readtime = readTime,
                    Isactive = false,
                    Publishdate = DateTime.Now,
                    Updateddate = DateTime.Now
                };

                article = articleBusiness.Add<Article>(article);

                if (article != null && article.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Makale başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(article),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Makale ekleme işlemi başarısız oldu.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                // Exception detayını loglayın veya geliştirme ortamında gösterin
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Beklenmeyen hata oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre makaleyi getirir
        [HttpPost("GetArticleById")]
        public string GetArticleById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);

                var article = articleBusiness.Get<Article>(id);

                if (article != null && article.Id > 0)
                {
                    using var context = new ArchidecoDbContext();
                   
                    var products = productBusiness.GetProductsByArticleId(id);
                    var newestArticles = articleBusiness.GetNewestArticles(id);
                    var relevantCompanies = articleBusiness.GetCompaniesByArticleProducts(id);


                    var viewModel = new ArticleDetailViewModel
                    {
                        Article = article,
                        ArticleProduct = products,
                        NewestArticles = newestArticles,
                        RelevantCompanies = relevantCompanies
  
                    };

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Makale ve ürünler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(viewModel),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Makale bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Makale getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetArticleByIdForAdmin")]
        public string GetArticleByIdForAdmin(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var article = articleBusiness.Get<Article>(id);

                if (article != null && article.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Makale başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(article),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Makale bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Makale getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre makale güncelleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateArticleById")]
        public string UpdateArticleById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var article = articleBusiness.Get<Article>(id);

                if (article != null && article.Id > 0)
                {
                    article.Title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                    article.Category = _parameters.FirstOrDefault(x => x.Key == "_category")?.Value;
                    article.Thumbnailurl = _parameters.FirstOrDefault(x => x.Key == "_thumbnailUrl")?.Value;
                    article.Imageurl = _parameters.FirstOrDefault(x => x.Key == "_imageUrl")?.Value;
                    article.Content = _parameters.FirstOrDefault(x => x.Key == "_content")?.Value;
                    article.Authorname = _parameters.FirstOrDefault(x => x.Key == "_authorName")?.Value;
                    article.Readtime = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_readTime")?.Value);
                    article.Isactive = false;
                    article.Updateddate = DateTime.Now;

                    var updated = articleBusiness.Update<Article>(article);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Makale başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Makale güncelleme başarısız oldu, lütfen bir süre sonra tekrar deneyiniz",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Güncellenecek makale bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Güncelleme sırasında beklenmedik bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Tüm makaleleri getirir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllArticles")]
        public string GetAllArticles()
        {
            try
            {
                var articles = articleBusiness.GetAll<Article>().ToList();

                if (articles.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Makaleler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(articles),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç makale bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Makale getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre makale silme işlemi yapar
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteArticleById")]
        public string DeleteArticleById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var article = articleBusiness.Get<Article>(id);

                if (article != null && article.Id > 0)
                {
                    bool isDeleted = articleBusiness.Delete<Article>(article);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Makale başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Makale silme işlemi başarısız oldu.",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Makale bulunamadı, silme işlemi yapılamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Silme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
