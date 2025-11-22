using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SiteUserServiceController : ControllerBase
    {
        SiteUserBusiness siteUserBusiness = SiteUserBusiness.Instance;
        /// <summary>
        /// Yeni Site Kullanıcısı ekler
        /// </summary>
        [HttpPost("AddSiteUser")]
        public string AddSiteUser(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var firstname = _parameters.FirstOrDefault(x => x.Key == "_firstname")?.Value;
                var lastname = _parameters.FirstOrDefault(x => x.Key == "_lastname")?.Value;
                var email = _parameters.FirstOrDefault(x => x.Key == "_email")?.Value;
                var phone = _parameters.FirstOrDefault(x => x.Key == "_phone")?.Value;
                var passwordhash = _parameters.FirstOrDefault(x => x.Key == "_passwordHash")?.Value;
                var acceptedUserAgreement = Convert.ToBoolean(_parameters.FirstOrDefault(x => x.Key == "_acceptedUserAgreement")?.Value);
                var acceptedPrivacyPolicy = Convert.ToBoolean(_parameters.FirstOrDefault(x => x.Key == "_acceptedPrivacyPolicy")?.Value);

                var siteUser = new Siteuser()
                {
                    Firstname = firstname,
                    Lastname = lastname,
                    Email = email,
                    Phone = phone,
                    Passwordhash = passwordhash,
                    Accepteduseragreement = acceptedUserAgreement,
                    Acceptedprivacypolicy = acceptedPrivacyPolicy,
                    Createddate = DateTime.Now,
                    Isactive = true
                };

                siteUser = siteUserBusiness.Add<Siteuser>(siteUser);

                if (siteUser != null && siteUser.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Site kullanıcısı başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(siteUser),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Site kullanıcısı eklenemedi.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Site kullanıcısı eklenirken hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Site Kullanıcısını Id'ye göre getirir
        /// </summary>
        [HttpPost("GetSiteUserById")]
        public string GetSiteUserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var user = siteUserBusiness.Get<Siteuser>(id);

                if (user != null && user.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Site kullanıcısı başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(user),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Kullanıcı bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Kullanıcı getirilirken hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Site Kullanıcısını günceller
        /// </summary>
        [HttpPost("UpdateSiteUserById")]
        public string UpdateSiteUserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (string.IsNullOrWhiteSpace(idStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "_id parametresi eksik.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var id = Convert.ToInt32(idStr);
                var user = siteUserBusiness.Get<Siteuser>(id);

                if (user != null && user.Id > 0)
                {
                    user.Firstname = _parameters.FirstOrDefault(x => x.Key == "_firstname")?.Value;
                    user.Lastname = _parameters.FirstOrDefault(x => x.Key == "_lastname")?.Value;
                    user.Email = _parameters.FirstOrDefault(x => x.Key == "_email")?.Value;
                    user.Phone = _parameters.FirstOrDefault(x => x.Key == "_phone")?.Value;


                    var acceptedAgreement = _parameters.FirstOrDefault(x => x.Key == "_acceptedUserAgreement")?.Value?.ToString();
                    var acceptedPrivacy = _parameters.FirstOrDefault(x => x.Key == "_acceptedPrivacyPolicy")?.Value?.ToString();

                    user.Accepteduseragreement = acceptedAgreement == "true" || acceptedAgreement == "True";
                    user.Acceptedprivacypolicy = acceptedPrivacy == "true" || acceptedPrivacy == "True";
                    user.Isactive = true;

                    var updatedUser = siteUserBusiness.Update<Siteuser>(user);

                    if (updatedUser != null && updatedUser.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Site kullanıcısı başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updatedUser),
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
                        Code = 404,
                        Message = "Kullanıcı bulunamadı.",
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
                    Message = "Güncelleme sırasında hata oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateUserPassword")]
        public string UpdateUserPassword(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (string.IsNullOrWhiteSpace(idStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "_id parametresi eksik.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var id = Convert.ToInt32(idStr);
                var user = siteUserBusiness.Get<Siteuser>(id);

                bool isPasswordValidated = siteUserBusiness.PasswordValidation(_parameters.FirstOrDefault(x => x.Key == "_oldPassword")?.Value, id);


                if (user != null && user.Id > 0 && isPasswordValidated)
                {
                    user.Passwordhash = _parameters.FirstOrDefault(x => x.Key == "_newPassword")?.Value;


                    var updatedUser = siteUserBusiness.Update<Siteuser>(user);

                    if (updatedUser != null && updatedUser.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Şifre başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updatedUser),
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
                        Code = 404,
                        Message = "Kullanıcı bulunamadı.",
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
                    Message = "Güncelleme sırasında hata oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Tüm site kullanıcılarını getirir
        /// </summary>
        [HttpPost("GetAllSiteUsers")]
        public string GetAllSiteUsers()
        {
            try
            {
                var users = siteUserBusiness.GetAll<Siteuser>().ToList();

                if (users.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Site kullanıcıları başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(users),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Hiç site kullanıcısı bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Site kullanıcıları getirilirken hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Email ve şifre ile kullanıcıyı kontrol eden fonksiyon. 
        /// </summary>
        [HttpPost("GetUserByUsernameAndPassword")]
        public string GetUserByUsernameAndPassword(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var _userName = _parameters.FirstOrDefault(x => x.Key == "_userName").Value;
                var _password = _parameters.FirstOrDefault(x => x.Key == "_password").Value;

                var user = siteUserBusiness.GetUserByUsernameAndPassword(_userName, _password);
                if (user == null)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Kullanıcı bilgilerinizi kontrol ederek tekrar deneyiniz",
                        Response = null,
                        Status = false
                    });

                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Status = true,
                        Code = 200,
                        Message = "OK",
                        Response = JsonConvert.SerializeObject(user)
                    });
                }

            }
            catch (Exception exc)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Status = false,
                    Code = 500,
                    Message = "Şu anda bu işlemi gerçekleştiremiyoruz. Lütfen daha sora tekrar deneyiniz.",
                    Response = null
                });
            }
        }

        /// <summary>
        /// Site kullanıcısını siler
        /// </summary>
        [HttpPost("DeleteSiteUserById")]
        public string DeleteSiteUserById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var user = siteUserBusiness.Get<Siteuser>(id);

                if (user != null && user.Id > 0)
                {
                    var isDeleted = siteUserBusiness.Delete<Siteuser>(user);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Site kullanıcısı başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Silme işlemi başarısız oldu.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Silinecek kullanıcı bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch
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