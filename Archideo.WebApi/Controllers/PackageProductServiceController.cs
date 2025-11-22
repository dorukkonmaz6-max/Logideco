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
    public class PackageproductServiceController : ControllerBase
    {
        PackageProductBusiness packageproductBusiness = PackageProductBusiness.Instance;

        [HttpPost("AddPackageproduct")]
        public string AddPackageproduct(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_packageid")?.Value);
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);

                var entity = new Packageproduct()
                {
                    Packageid = packageId,
                    Productid = productId,
                    Createddate = DateTime.Now,
                };

                entity = packageproductBusiness.Add<Packageproduct>(entity);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Packageproduct başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Packageproduct ekleme işlemi başarısız oldu.",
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

        [HttpPost("UpdatePackageproductById")]
        public string UpdatePackageproductById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var entity = packageproductBusiness.Get<Packageproduct>(id);

                if (entity != null && entity.Id > 0)
                {
                    entity.Packageid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_packageid")?.Value);
                    entity.Productid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);

                    var updated = packageproductBusiness.Update<Packageproduct>(entity);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Packageproduct başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Packageproduct güncelleme işlemi başarısız oldu.",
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
                        Message = "Güncellenecek packageproduct bulunamadı.",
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

        [HttpPost("DeletePackageproductById")]
        public string DeletePackageproductById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var entity = packageproductBusiness.Get<Packageproduct>(id);

                if (entity != null && entity.Id > 0)
                {
                    bool deleted = packageproductBusiness.Delete<Packageproduct>(entity);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Packageproduct başarıyla silindi.",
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
                        Message = "Silinecek packageproduct bulunamadı.",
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

        [HttpPost("GetPackageproductById")]
        public string GetPackageproductById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var entity = packageproductBusiness.Get<Packageproduct>(id);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Packageproduct başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Packageproduct bulunamadı.",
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

        [HttpPost("GetAllPackageproducts")]
        public string GetAllPackageproducts()
        {
            try
            {
                var list = packageproductBusiness.GetAll<Packageproduct>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Packageproductlar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç packageproduct bulunamadı.",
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
                    Message = "Listeleme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
