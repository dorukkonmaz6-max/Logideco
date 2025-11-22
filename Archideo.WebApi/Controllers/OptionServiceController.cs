using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideco.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OptionServiceController : ControllerBase
    {
        OptionBusiness optionBusiness = OptionBusiness.Instance;

        [HttpPost("GetOptionsByGroupId")]
        public string GetOptionsByGroupId(List<ServiceParameterObject> _parameters)
        {
            var groupIdParam = _parameters.FirstOrDefault(p => p.Key == "_groupId");

            if (groupIdParam != null && int.TryParse(groupIdParam.Value, out int groupId))
            {
                var options = new OptionBusiness().GetOptionsByGroupId(groupId);

                if (options != null && options.Any())
                {
                    var result = options.Select(o => new
                    {
                        o.Id,
                        o.Name
                    }).ToList();

                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Status = true,
                        Response = JsonConvert.SerializeObject(result)
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Status = false,
                        Response = "Seçenek bulunamadı."
                    });
                }
            }
            else
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Status = false,
                    Response = "Geçersiz parametre."
                });
            }
        }



        /// <summary>
        /// Opsiyon ekleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddOption")]
        public string AddOption(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var optionGroupId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_optionGroupId")?.Value);
                var name = _parameters.FirstOrDefault(x => x.Key == "_name")?.Value;

                var entity = new Option()
                {
                    Optiongroupid = optionGroupId,
                    Name = name,
                };

                entity = optionBusiness.Add<Option>(entity);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Option başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Option ekleme işlemi başarısız oldu.",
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
                    Message = "Ekleme sırasında hata oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }

        }

        /// <summary>
        /// Id'e göre opsiyon güncelleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateOptionById")]
        public string UpdateOptionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var option = optionBusiness.Get<Option>(id);

                if (option != null && option.Id > 0)
                {
                    option.Optiongroupid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_optionGroupId")?.Value);
                    option.Name = _parameters.FirstOrDefault(x => x.Key == "_name")?.Value;

                    var updated = optionBusiness.Update<Option>(option);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Option başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Option güncelleme başarısız oldu.",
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
                        Message = "Güncellenecek option bulunamadı.",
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
                    Message = "Güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre opsiyon silme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteOptionById")]
        public string DeleteOptionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var option = optionBusiness.Get<Option>(id);

                if (option != null && option.Id > 0)
                {
                    bool deleted = optionBusiness.Delete<Option>(option);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Option başarıyla silindi.",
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
                        Message = "Silinecek option bulunamadı.",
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
                    Message = "Silme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre opsiyon getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetOptionById")]
        public string GetOptionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var option = optionBusiness.Get<Option>(id);

                if (option != null && option.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Option başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(option),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Option bulunamadı.",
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
                    Message = "Getirme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Bütün opsiyonları getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllOptions")]
        public string GetAllOptions()
        {
            try
            {
                var list = optionBusiness.GetAll<Option>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Optionlar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç option bulunamadı.",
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
                    Message = "Listeleme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
