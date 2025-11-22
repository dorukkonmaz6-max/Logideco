using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductCategoryServiceController : ControllerBase
    {
        CategoryBusiness categoryBusiness = CategoryBusiness.Instance;

        [HttpPost("GetCategoryDetail")]
        public string GetCategoryDetail(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var categoryid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_categoryId")?.Value ?? "0");

                var companiesStr = _parameters.FirstOrDefault(x => x.Key == "_companies")?.Value;
                List<int> companyIds = null;
                if (!string.IsNullOrEmpty(companiesStr))
                {
                    companyIds = companiesStr.Split(',').Select(c => int.Parse(c)).ToList();
                }

                var optionsStr = _parameters.FirstOrDefault(x => x.Key == "_options")?.Value;
                List<int> optionIds = null;
                if (!string.IsNullOrEmpty(optionsStr))
                {
                    optionIds = optionsStr.Split(',').Select(o => int.Parse(o)).ToList();
                }


                var result = categoryBusiness.GetCategoryDetail(categoryid, companyIds, optionIds);

                if (result != null)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Status = true,
                        Message = "OK",
                        Response = JsonConvert.SerializeObject(result)
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Status = false,
                        Message = "Başarısız",
                        Response = null
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Status = false,
                    Message = "Beklenmedik bir hata oluştu: " + ex.Message,
                    Response = null
                });
            }
        }

        [HttpPost("AddSubCategory")]
        public string AddSubCategory([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var nameTurkish = parameters.FirstOrDefault(x => x.Key == "_nameturkish")?.Value;
                var nameEnglish = parameters.FirstOrDefault(x => x.Key == "_nameenglish")?.Value;
                var mainCategoryIdStr = parameters.FirstOrDefault(x => x.Key == "_maincategoryid")?.Value;
                var categoryImageUrl = parameters.FirstOrDefault(x => x.Key == "_categoryimageurl")?.Value;

                int mainCategoryId = 0;
                if (!string.IsNullOrEmpty(mainCategoryIdStr))
                {
                    int.TryParse(mainCategoryIdStr, out mainCategoryId);
                }

                var subCategory = new Category()
                {
                    Nameturkish = nameTurkish,
                    Nameenglish = nameEnglish,
                    Maincategoryid = mainCategoryId,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now,
                    Categoryimageurl = categoryImageUrl
                };

                subCategory = categoryBusiness.Add<Category>(subCategory);

                if (subCategory != null && subCategory.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Alt kategori başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(subCategory),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Alt kategori ekleme işlemi başarısız oldu.",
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
                    Message = "Alt kategori eklenirken hata oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("AddProductCategory")]
        public string AddProductCategory(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var nameTurkish = _parameters.FirstOrDefault(x => x.Key == "_nameturkish")?.Value;
                var nameEnglish = _parameters.FirstOrDefault(x => x.Key == "_nameenglish")?.Value;
                var mainCategoryIdStr = _parameters.FirstOrDefault(x => x.Key == "_maincategoryid")?.Value;
                int mainCategoryId = 0;
                if (!string.IsNullOrEmpty(mainCategoryIdStr))
                {
                    int.TryParse(mainCategoryIdStr, out mainCategoryId);
                }
                var categoryImageUrl = _parameters.FirstOrDefault(x => x.Key == "_categoryimageurl")?.Value;

                var category = new Category()
                {
                    Nameturkish = nameTurkish,
                    Nameenglish = nameEnglish,
                    Maincategoryid = mainCategoryId,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now,
                    Categoryimageurl = categoryImageUrl
                };

                category = categoryBusiness.Add<Category>(category);

                if (category != null && category.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kategori başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(category),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kategori ekleme işlemi başarısız oldu.",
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
                    Message = "Kategori eklenirken hata oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateProductCategoryById")]
        public string UpdateProductCategoryById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var category = categoryBusiness.Get<Category>(id);

                if (category != null && category.Id > 0)
                {
                    category.Nameturkish = _parameters.FirstOrDefault(x => x.Key == "_nameturkish")?.Value;
                    category.Nameenglish = _parameters.FirstOrDefault(x => x.Key == "_nameenglish")?.Value;
                    category.Categoryimageurl = _parameters.FirstOrDefault(x => x.Key == "_categoryimageurl")?.Value;
                    category.Updateddate = DateTime.Now;
                    category.Isactive = true;

                    var updated = categoryBusiness.Update<Category>(category);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Kategori başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Kategori güncelleme işlemi başarısız oldu.",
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
                        Message = "Güncellenecek kategori bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Kategori güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("DeleteProductCategoryById")]
        public string DeleteProductCategoryById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var category = categoryBusiness.Get<Category>(id);

                if (category != null && category.Id > 0)
                {
                    bool isDeleted = categoryBusiness.Delete<Category>(category);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Kategori başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Kategori silme işlemi başarısız oldu.",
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
                        Message = "Silinecek kategori bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Kategori silme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetProductCategoryById")]
        public string GetProductCategoryById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var category = categoryBusiness.Get<Category>(id);

                if (category != null && category.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kategori başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(category),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kategori bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Kategori getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetAllProductCategories")]
        public string GetAllProductCategories()
        {
            try
            {
                var categories = categoryBusiness.GetAll<Category>().ToList();

                if (categories.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kategoriler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(categories),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kategori bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Kategorileri getirirken hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetMainCategoryWithAllProducts")]
        public string GetMainCategoryWithAllProducts([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                // Parametreleri al
                var mainCategoryIdParam = parameters.FirstOrDefault(p => p.Key == "_mainCategoryId");
                if (mainCategoryIdParam == null || !int.TryParse(mainCategoryIdParam.Value, out int mainCategoryId))
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Status = false,
                        Message = "Geçersiz veya eksik mainCategoryId parametresi."
                    });
                }

                // İsteğe bağlı parametreler
                var selectedBrandIds = parameters
                    .FirstOrDefault(p => p.Key == "_selectedBrandIds")?.Value;
                var selectedOptionIds = parameters
                    .FirstOrDefault(p => p.Key == "_selectedOptionIds")?.Value;

                // String listeyi int listesine çevir
                List<int> brandIdList = null;
                if (!string.IsNullOrEmpty(selectedBrandIds))
                {
                    brandIdList = selectedBrandIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => int.TryParse(s, out int val) ? val : 0)
                        .Where(x => x > 0).ToList();
                }

                List<int> optionIdList = null;
                if (!string.IsNullOrEmpty(selectedOptionIds))
                {
                    optionIdList = selectedOptionIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => int.TryParse(s, out int val) ? val : 0)
                        .Where(x => x > 0).ToList();
                }

                // Business katmanını çağır (burada senin verdiğin metod)
                var categoryBusiness = new CategoryBusiness();
                var result = categoryBusiness.GetMainCategoryWithAllProducts(mainCategoryId, brandIdList, optionIdList);

                if (result == null)
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Status = false,
                        Message = "Kategori bulunamadı."
                    });
                }

                // Başarılı dönüş
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Status = true,
                    Response = JsonConvert.SerializeObject(result)
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Status = false,
                    Message = "Hata: " + ex.Message
                });
            }
        }

        [HttpPost("GetSelectedCategoryByProductId")]
        public string GetSelectedCategoryByProductId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productid")?.Value;
                if (!int.TryParse(productIdStr, out int productId) || productId <= 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Status = false,
                        Message = "Geçersiz ürün ID"
                    });
                }

                // ProductCategory tablosundan çek
                var productCategory = categoryBusiness.GetAll<Productcategory>()
                    .FirstOrDefault(pc => pc.ProductId == productId);

                if (productCategory == null || productCategory.CategoryId == null)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Status = false,
                        Message = "Ürünün atanmış kategorisi yok."
                    });
                }

                // Seçili alt kategoriyi bul
                var subCategory = categoryBusiness.Get<Category>(productCategory.CategoryId.Value);

                if (subCategory == null)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Status = false,
                        Message = "Kategori bulunamadı."
                    });
                }

                // Ana kategoriyi bul
                var mainCategory = categoryBusiness.Get<Category>(subCategory.Maincategoryid ?? 0);

                var responseData = new
                {
                    mainCategoryId = subCategory.Maincategoryid,
                    subCategoryId = subCategory.Id,
                    mainCategoryName = mainCategory?.Nameturkish ?? "",
                    subCategoryName = subCategory.Nameturkish
                };

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Status = true,
                    Message = "Ürünün kategorisi getirildi.",
                    Response = JsonConvert.SerializeObject(responseData)
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Status = false,
                    Message = "Beklenmeyen hata: " + ex.Message
                });
            }
        }

        [HttpPost("GetMainCategories")]
        public string GetMainCategories()
        {
            try
            {

                var mainCategories = categoryBusiness.GetMainCategories();

                if (mainCategories != null && mainCategories.Any())
                {

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ana kategoriler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(mainCategories),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç ana kategori bulunamadı.",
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
                    Message = "Ana kategorileri getirirken bir sunucu hatası oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

    }
}