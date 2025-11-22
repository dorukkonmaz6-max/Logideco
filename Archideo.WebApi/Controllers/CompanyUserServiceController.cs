using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CompanyUserServiceController : ControllerBase
    {
        CompanyUserBusiness companyuserBusiness = CompanyUserBusiness.Instance;


        /// <summary>
        /// Firma admini ekleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddCompanyuser")]
        public string AddCompanyuser(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var firstname = _parameters.FirstOrDefault(x => x.Key == "_firstname")?.Value;
                var lastname = _parameters.FirstOrDefault(x => x.Key == "_lastname")?.Value;
                var email = _parameters.FirstOrDefault(x => x.Key == "_email")?.Value;
                var password = _parameters.FirstOrDefault(x => x.Key == "_password")?.Value;
                var role = _parameters.FirstOrDefault(x => x.Key == "_role")?.Value;
                var iscompanyadmin = Convert.ToBoolean(_parameters.FirstOrDefault(x => x.Key == "_iscompanyadmin")?.Value);

                var user = new Companyuser()
                {
                    Companyid = companyid,
                    Firstname = firstname,
                    Lastname = lastname,
                    Email = email,
                    Password = password,
                    Role = role,
                    Iscompanyadmin = iscompanyadmin,
                    Isactive = true
                };

                user = companyuserBusiness.Add<Companyuser>(user);

                if (user != null && user.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kullanıcı başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(user),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kullanıcı ekleme işlemi başarısız oldu.",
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
                    Message = "Beklenmedik bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Id'e göre firma yetkilisini güncelleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateCompanyuserById")]
        public string UpdateCompanyuserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var user = companyuserBusiness.Get<Companyuser>(id);

                if (user != null && user.Id > 0)
                {
                    user.Companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                    user.Firstname = _parameters.FirstOrDefault(x => x.Key == "_firstname")?.Value;
                    user.Lastname = _parameters.FirstOrDefault(x => x.Key == "_lastname")?.Value;
                    user.Email = _parameters.FirstOrDefault(x => x.Key == "_email")?.Value;
                    user.Password = _parameters.FirstOrDefault(x => x.Key == "_password")?.Value;
                    user.Role = _parameters.FirstOrDefault(x => x.Key == "_role")?.Value;
                    user.Iscompanyadmin = Convert.ToBoolean(_parameters.FirstOrDefault(x => x.Key == "_iscompanyadmin")?.Value);
                    user.Isactive = true;

                    var updated = companyuserBusiness.Update<Companyuser>(user);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Kullanıcı başarıyla güncellendi.",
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
                        Message = "Güncellenecek kullanıcı bulunamadı.",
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
        /// Id'e göre firma adminini getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCompanyuserById")]
        public string GetCompanyuserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var user = companyuserBusiness.Get<Companyuser>(id);

                if (user != null && user.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kullanıcı başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(user),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kullanıcı bulunamadı.",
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
        /// Id'e göre firmad adminini sil
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteCompanyuserById")]
        public string DeleteCompanyuserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var user = companyuserBusiness.Get<Companyuser>(id);

                if (user != null && user.Id > 0)
                {
                    bool deleted = companyuserBusiness.Delete<Companyuser>(user);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Kullanıcı başarıyla silindi.",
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
                        Message = "Silinecek kullanıcı bulunamadı.",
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
        /// Bütün firma adminlerini getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllCompanyusers")]
        public string GetAllCompanyusers()
        {
            try
            {
                var list = companyuserBusiness.GetAll<Companyuser>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kullanıcı listesi başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç kullanıcı bulunamadı.",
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
                    Message = "Listeleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
