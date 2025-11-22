using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OptiongroupServiceController : ControllerBase
    {
        OptionGroupBusiness business = OptionGroupBusiness.Instance;

        /// <summary>
        /// Opsiyon grubu ekleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddOptiongroup")]
        public string AddOptiongroup(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var name = _parameters.FirstOrDefault(x => x.Key == "_name")?.Value;

                var entity = new Optiongroup()
                {
                    Name = name ?? string.Empty
                };

                entity = business.Add<Optiongroup>(entity);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Optiongroup başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Optiongroup ekleme işlemi başarısız oldu.",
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
                    Message = "Ekleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre opsiyon grubunu güncelleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateOptiongroupById")]
        public string UpdateOptiongroupById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (!int.TryParse(idStr, out int id) || id <= 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçersiz id değeri.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var entity = business.Get<Optiongroup>(id);

                if (entity != null && entity.Id > 0)
                {
                    var name = _parameters.FirstOrDefault(x => x.Key == "_name")?.Value;
                    entity.Name = name ?? entity.Name;

                    var updated = business.Update<Optiongroup>(entity);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Optiongroup başarıyla güncellendi.",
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
                        Message = "Güncellenecek optiongroup bulunamadı.",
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
        /// Id'e göre opsiyon grubu silme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteOptiongroupById")]
        public string DeleteOptiongroupById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (!int.TryParse(idStr, out int id) || id <= 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçersiz id değeri.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var entity = business.Get<Optiongroup>(id);

                if (entity != null && entity.Id > 0)
                {
                    bool deleted = business.Delete<Optiongroup>(entity);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Optiongroup başarıyla silindi.",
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
                        Message = "Silinecek optiongroup bulunamadı.",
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
        /// Id'e göre opsiyon grubu getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetOptiongroupById")]
        public string GetOptiongroupById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (!int.TryParse(idStr, out int id) || id <= 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçersiz id değeri.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var entity = business.Get<Optiongroup>(id);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Optiongroup başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Optiongroup bulunamadı.",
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
                    Message = "Getirme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Bütün opsiyon gruplarını getirir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllOptiongroups")]
        public string GetAllOptiongroups()
        {
            try
            {
                var list = business.GetAll<Optiongroup>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Optiongrouplar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç optiongroup bulunamadı.",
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
