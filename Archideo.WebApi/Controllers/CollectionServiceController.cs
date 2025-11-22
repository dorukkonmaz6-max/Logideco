using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CollectionServiceController : ControllerBase
    {
        CollectionBusiness collectionBusiness = CollectionBusiness.Instance;


        /// <summary>
        /// Koleksinon ekleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddCollection")]
        public string AddCollection(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var brandid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_brandid")?.Value);
                var collectionname = _parameters.FirstOrDefault(x => x.Key == "_collectionname")?.Value;
                var collectioncode = _parameters.FirstOrDefault(x => x.Key == "_collectioncode")?.Value;
                var season = _parameters.FirstOrDefault(x => x.Key == "_season")?.Value;
                var year = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_year")?.Value);
                var description = _parameters.FirstOrDefault(x => x.Key == "_description")?.Value;

                var collection = new Collection()
                {
                    Brandid = brandid,
                    Collectionname = collectionname,
                    Collectioncode = collectioncode,
                    Season = season,
                    Year = year,
                    Description = description,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now,
                    Isactive = true
                };

                collection = collectionBusiness.Add<Collection>(collection);

                if (collection != null && collection.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Koleksiyon başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(collection),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Koleksiyon ekleme işlemi başarısız oldu.",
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
                    Message = "Beklenmedik bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Id'e göre koleksiyon güncelleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateCollectionById")]
        public string UpdateCollectionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var collection = collectionBusiness.Get<Collection>(id);

                if (collection != null && collection.Id > 0)
                {
                    collection.Brandid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_brandid")?.Value);
                    collection.Collectionname = _parameters.FirstOrDefault(x => x.Key == "_collectionname")?.Value;
                    collection.Collectioncode = _parameters.FirstOrDefault(x => x.Key == "_collectioncode")?.Value;
                    collection.Season = _parameters.FirstOrDefault(x => x.Key == "_season")?.Value;
                    collection.Year = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_year")?.Value);
                    collection.Description = _parameters.FirstOrDefault(x => x.Key == "_description")?.Value;
                    collection.Updateddate = DateTime.Now;
                    collection.Isactive = true;

                    var updated = collectionBusiness.Update<Collection>(collection);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Koleksiyon başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Güncelleme işlemi başarısız oldu.",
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
                        Message = "Güncellenecek koleksiyon bulunamadı.",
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
                    Message = "Güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Id'e göre koleksiyon silme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteCollectionById")]
        public string DeleteCollectionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var collection = collectionBusiness.Get<Collection>(id);

                if (collection != null && collection.Id > 0)
                {
                    bool isDeleted = collectionBusiness.Delete<Collection>(collection);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Koleksiyon başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Silme işlemi başarısız oldu.",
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
                        Message = "Silinecek koleksiyon bulunamadı.",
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


        /// <summary>
        /// Id'e göre koleksiyonu getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCollectionById")]
        public string GetCollectionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var collection = collectionBusiness.Get<Collection>(id);

                if (collection != null && collection.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Koleksiyon başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(collection),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Koleksiyon bulunamadı.",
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
                    Message = "Getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// bütün koleksiyonları getirir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllCollections")]
        public string GetAllCollections()
        {
            try
            {
                var list = collectionBusiness.GetAll<Collection>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Koleksiyonlar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç koleksiyon bulunamadı.",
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
                    Message = "Listeleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
