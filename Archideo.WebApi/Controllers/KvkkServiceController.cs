using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities; // Kvkk entity
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class KvkkServiceController : ControllerBase
    {
        private readonly KvkkBusiness kvkkBusiness = KvkkBusiness.Instance;

        /// <summary>KVKK metni ekler</summary>
        [HttpPost("AddKvkk")]
        public string AddKvkk(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var title = _parameters.FirstOrDefault(p => p.Key == "_title")?.Value;
                var text = _parameters.FirstOrDefault(p => p.Key == "_text")?.Value;

                if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(text))
                {
                    var entity = new Kvkk { Title = title, Text = text };
                    var added = kvkkBusiness.Add(entity);

                    if (added != null && added.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 200,
                            Message = "KVKK metni başarıyla eklendi.",
                            Response = JsonConvert.SerializeObject(added),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 400,
                            Message = "KVKK metni ekleme işlemi başarısız.",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Lütfen _title ve _text gönderiniz.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (System.Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (AddKvkk): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>Id’e göre KVKK metnini getirir</summary>
        [HttpPost("GetKvkkById")]
        public string GetKvkkById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(p => p.Key == "_id")?.Value;

                if (int.TryParse(idStr, out int id) && id > 0)
                {
                    var entity = kvkkBusiness.Get<Kvkk>(id);

                    if (entity != null && entity.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 200,
                            Message = "KVKK metni başarıyla getirildi.",
                            Response = JsonConvert.SerializeObject(entity),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 404,
                            Message = "KVKK metni bulunamadı.",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Geçerli _id gönderiniz.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (System.Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (GetKvkkById): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>Tüm KVKK metinlerini getirir</summary>
        [HttpPost("GetAllKvkk")]
        public string GetAllKvkk()
        {
            try
            {
                var list = kvkkBusiness.GetAll<Kvkk>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Kayıtlar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Herhangi bir KVKK metni bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (System.Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (GetAllKvkk): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>Id’e göre KVKK metnini günceller</summary>
        [HttpPost("UpdateKvkkById")]
        public string UpdateKvkkById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(p => p.Key == "_id")?.Value;

                if (int.TryParse(idStr, out int id) && id > 0)
                {
                    var entity = kvkkBusiness.Get<Kvkk>(id);

                    if (entity != null && entity.Id > 0)
                    {
                        var title = _parameters.FirstOrDefault(p => p.Key == "_title")?.Value;
                        var text = _parameters.FirstOrDefault(p => p.Key == "_text")?.Value;

                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            entity.Title = title;
                        }
                        else
                        {
                            // mevcut değeri koru
                        }

                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            entity.Text = text;
                        }
                        else
                        {
                            // mevcut değeri koru
                        }

                        var updated = kvkkBusiness.Update(entity);

                        if (updated != null && updated.Id > 0)
                        {
                            return JsonConvert.SerializeObject(new ApiResult
                            {
                                Code = 200,
                                Message = "KVKK metni başarıyla güncellendi.",
                                Response = JsonConvert.SerializeObject(updated),
                                Status = true
                            });
                        }
                        else
                        {
                            return JsonConvert.SerializeObject(new ApiResult
                            {
                                Code = 400,
                                Message = "Güncelleme işlemi başarısız.",
                                Response = string.Empty,
                                Status = false
                            });
                        }
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 404,
                            Message = "Güncellenecek KVKK metni bulunamadı.",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Geçerli _id gönderiniz.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (System.Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (UpdateKvkkById): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>Id’e göre KVKK metnini siler</summary>
        [HttpPost("DeleteKvkkById")]
        public string DeleteKvkkById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(p => p.Key == "_id")?.Value;

                if (int.TryParse(idStr, out int id) && id > 0)
                {
                    var entity = kvkkBusiness.Get<Kvkk>(id);

                    if (entity != null && entity.Id > 0)
                    {
                        var deleted = kvkkBusiness.Delete(entity);

                        if (deleted)
                        {
                            return JsonConvert.SerializeObject(new ApiResult
                            {
                                Code = 200,
                                Message = "Silme başarılı.",
                                Response = string.Empty,
                                Status = true
                            });
                        }
                        else
                        {
                            return JsonConvert.SerializeObject(new ApiResult
                            {
                                Code = 400,
                                Message = "Silme işlemi başarısız.",
                                Response = string.Empty,
                                Status = false
                            });
                        }
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 404,
                            Message = "Silinecek veri bulunamadı.",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Geçerli _id gönderiniz.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (System.Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (DeleteKvkkById): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
