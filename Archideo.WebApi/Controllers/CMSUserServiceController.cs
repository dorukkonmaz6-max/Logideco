using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CmsUserServiceController : ControllerBase
    {
        CmsUserBusiness cmsUserBusiness = CmsUserBusiness.Instance;

        /// <summary>
        /// Yeni CMS kullanıcı ekler
        /// </summary>
        [HttpPost("AddCmsUser")]
        public string AddCmsUser(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var firstname = _parameters.FirstOrDefault(x => x.Key == "_firstname")?.Value;
                var lastname = _parameters.FirstOrDefault(x => x.Key == "_lastname")?.Value;
                var email = _parameters.FirstOrDefault(x => x.Key == "_email")?.Value;
                var password = _parameters.FirstOrDefault(x => x.Key == "_password")?.Value;
                var role = _parameters.FirstOrDefault(x => x.Key == "_role")?.Value;

                var cmsUser = new Cmsuser()
                {
                    Firstname = firstname,
                    Lastname = lastname,
                    Email = email,
                    Password = password,
                    Role = role,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now
                };

                cmsUser = cmsUserBusiness.Add<Cmsuser>(cmsUser);

                if (cmsUser != null && cmsUser.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "CMS kullanıcı başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(cmsUser),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "CMS kullanıcı ekleme işlemi başarısız oldu.",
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
                    Message = "Beklenmeyen hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'ye göre CMS kullanıcı getirir
        /// </summary>
        [HttpPost("GetCmsUserById")]
        public string GetCmsUserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var cmsUser = cmsUserBusiness.Get<Cmsuser>(id);

                if (cmsUser != null && cmsUser.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "CMS kullanıcı başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(cmsUser),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "CMS kullanıcı bulunamadı.",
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
                    Message = "CMS kullanıcı getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateCmsUserById")]
        public string UpdateCmsUserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var cmsUser = cmsUserBusiness.Get<Cmsuser>(id);

                if (cmsUser != null && cmsUser.Id > 0) // <-- önce başarı kontrolü
                {
                    cmsUser.Firstname = _parameters.FirstOrDefault(x => x.Key == "_firstname")?.Value;
                    cmsUser.Lastname = _parameters.FirstOrDefault(x => x.Key == "_lastname")?.Value;
                    cmsUser.Email = _parameters.FirstOrDefault(x => x.Key == "_email")?.Value;

                    var pass = _parameters.FirstOrDefault(x => x.Key == "_password")?.Value;
                    if (!string.IsNullOrWhiteSpace(pass))
                    {
                        cmsUser.Password = pass; // hash zaten controller’da yapılmış geliyor
                    }

                    cmsUser.Role = _parameters.FirstOrDefault(x => x.Key == "_role")?.Value;
                    cmsUser.Isactive = true;
                    cmsUser.Updateddate = DateTime.Now;

                    var updated = cmsUserBusiness.Update<Cmsuser>(cmsUser);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult { Code = 200, Message = "CMS kullanıcı başarıyla güncellendi.", Response = JsonConvert.SerializeObject(updated), Status = true });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult { Code = 400, Message = "CMS kullanıcı güncelleme başarısız oldu.", Response = string.Empty, Status = false });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult { Code = 400, Message = "CMS kullanıcı bulunamadı.", Response = string.Empty, Status = false });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult { Code = 500, Message = "CMS kullanıcı güncelleme sırasında hata oluştu.", Response = string.Empty, Status = false });
            }
        }


        /// <summary>
        /// Tüm CMS kullanıcılarını getirir
        /// </summary>
        [HttpPost("GetAllCmsUsers")]
        public string GetAllCmsUsers()
        {
            try
            {
                var users = cmsUserBusiness.GetAll<Cmsuser>().ToList();

                if (users.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "CMS kullanıcıları başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(users),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç CMS kullanıcısı bulunamadı.",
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
                    Message = "CMS kullanıcıları getirilirken hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Email (userName) + HASHLENMİŞ password ile giriş
        /// </summary>
        [HttpPost("GetUserByUsernameAndPassword")]
        public string GetUserByUsernameAndPassword(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var _userName = _parameters.FirstOrDefault(x => x.Key == "_userName")?.Value?.Trim();
                var _password = _parameters.FirstOrDefault(x => x.Key == "_password")?.Value;

                if (string.IsNullOrWhiteSpace(_userName) || string.IsNullOrWhiteSpace(_password))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kullanıcı bilgilerinizi kontrol ederek tekrar deneyiniz",
                        Response = null,
                        Status = false
                    });
                }

                // Not: Controller tarafı şifreyi MD5'leyip gönderiyor. API hash üretmez.
                var user = cmsUserBusiness
                    .GetAll<Cmsuser>()
                    .FirstOrDefault(u => u.Email == _userName
                                      && u.Password == _password
                                      && (u.Isactive == true)); // bool? güvenli

                if (user != null && user.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Status = true,
                        Code = 200,
                        Message = "OK",
                        Response = JsonConvert.SerializeObject(user)
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kullanıcı bilgilerinizi kontrol ederek tekrar deneyiniz",
                        Response = null,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Status = false,
                    Code = 500,
                    Message = "Şu anda bu işlemi gerçekleştiremiyoruz. Lütfen daha sonra tekrar deneyiniz.",
                    Response = null
                });
            }
        }



        /// <summary>
        /// Id'ye göre CMS kullanıcı siler
        /// </summary>
        [HttpPost("DeleteCmsUserById")]
        public string DeleteCmsUserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var cmsUser = cmsUserBusiness.Get<Cmsuser>(id);

                if (cmsUser != null && cmsUser.Id > 0)
                {
                    bool isDeleted = cmsUserBusiness.Delete<Cmsuser>(cmsUser);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "CMS kullanıcı başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "CMS kullanıcı silme işlemi başarısız oldu.",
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
                        Message = "CMS kullanıcı bulunamadı, silme işlemi yapılamadı.",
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
                    Message = "CMS kullanıcı silme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
