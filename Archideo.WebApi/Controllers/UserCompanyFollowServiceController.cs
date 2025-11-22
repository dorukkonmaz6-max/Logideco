using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserCompanyFollowServiceController : ControllerBase
    {
        [HttpPost("AddFollow")]
        public string AddFollow([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
              
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userid")?.Value;
                var companyIdStr = _parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value;

            
                if (string.IsNullOrEmpty(userIdStr) || string.IsNullOrEmpty(companyIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik. (_userid, _companyid)",
                        Response = string.Empty,
                        Status = false
                    });
                }

                int userId = Convert.ToInt32(userIdStr);
                int companyId = Convert.ToInt32(companyIdStr);

          
                var entity = UserCompanyFollowBusiness.Instance.AddUserCompanyFollow(userId, companyId);

                if (entity == null)
                {
              
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 409,
                        Message = "Bu firmayı zaten takip ediyorsunuz.",
                        Response = string.Empty,
                        Status = false
                    });
                }

              
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 200,
                    Message = "Takip işlemi başarıyla gerçekleştirildi.",
                    Response = JsonConvert.SerializeObject(entity),
                    Status = true
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Takip işlemi sırasında hata oluştu: " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetFollowedCompaniesByUserId")]
        public string GetFollowedCompaniesByUserId([FromBody] List<ServiceParameterObject> parameters)
        {
            ApiResult result = new ApiResult();

            try
            {
                var _userId = parameters.FirstOrDefault(x => x.Key == "_userid")?.Value;

                if (string.IsNullOrEmpty(_userId))
                {
                    result.Code = 400;
                    result.Message = "Kullanıcı ID bilgisi eksik.";
                    result.Status = false;
                    result.Response = null;
                }
                else
                {
                    int userId = Convert.ToInt32(_userId);

                    var follows = UserCompanyFollowBusiness.Instance
                        .GetAll<UserCompanyFollow>()
                        .Where(x => x.UserId == userId)
                        .ToList();

                    if (follows.Any())
                    {
                        List<Company> followedCompanies = new List<Company>();

                        foreach (var follow in follows)
                        {
                            if (follow.CompanyId.HasValue && follow.CompanyId > 0)
                            {
                                var company = CompanyBusiness.Instance.Get<Company>(follow.CompanyId.Value);
                                if (company != null && company.Id > 0)
                                {
                                    followedCompanies.Add(company);
                                }
                            }
                        }

                        if (followedCompanies.Any())
                        {
                            result.Code = 200;
                            result.Message = "Kullanıcının takip ettiği firmalar başarıyla getirildi.";
                            result.Status = true;
                            result.Response = JsonConvert.SerializeObject(followedCompanies); 
                        }
                        else
                        {
                            result.Code = 404;
                            result.Message = "Takip edilen firma bulunamadı.";
                            result.Status = false;
                            result.Response = null;
                        }
                    }
                    else
                    {
                        result.Code = 404;
                        result.Message = "Kullanıcının herhangi bir firma takibi bulunmamaktadır.";
                        result.Status = false;
                        result.Response = null;
                    }
                }

                return JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "Takip edilen firmalar getirilirken hata oluştu: " + ex.Message;
                result.Status = false;
                result.Response = null;
                return JsonConvert.SerializeObject(result);
            }
        }

        [HttpPost("GetFollowedCompaniesWithJoin")]
        public string GetFollowedCompaniesWithJoin([FromBody] List<ServiceParameterObject> parameters)
        {
            ApiResult result = new ApiResult();

            try
            {
                var _userId = parameters.FirstOrDefault(x => x.Key == "_userid")?.Value;

                if (string.IsNullOrEmpty(_userId))
                {
                    result.Code = 400;
                    result.Message = "Kullanıcı ID bilgisi eksik.";
                    result.Status = false;
                    result.Response = null;
                }
                else
                {
                    int userId = Convert.ToInt32(_userId);

                    var companies = UserCompanyFollowBusiness.Instance.GetFollowedCompaniesWithJoin(userId);

                    if (companies.Any())
                    {
                        result.Code = 200;
                        result.Message = "Kullanıcının takip ettiği firmalar başarıyla getirildi.";
                        result.Status = true;
                        result.Response = JsonConvert.SerializeObject(companies);
                    }
                    else
                    {
                        result.Code = 404;
                        result.Message = "Takip edilen firma bulunamadı.";
                        result.Status = false;
                        result.Response = null;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "Takip edilen firmalar getirilirken hata oluştu: " + ex.Message;
                result.Status = false;
                result.Response = null;
            }

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost("UnfollowUserCompany")]
        public string UnfollowUserCompany([FromBody] List<ServiceParameterObject> parameters)
        {
            ApiResult result = new ApiResult();

            try
            {
                var _userId = parameters.FirstOrDefault(x => x.Key == "_userid")?.Value;
                var _companyId = parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value;

                if (string.IsNullOrEmpty(_userId) || string.IsNullOrEmpty(_companyId))
                {
                    result.Code = 400;
                    result.Message = "Kullanıcı veya firma bilgisi eksik.";
                    result.Status = false;
                    result.Response = null;
                }
                else
                {
                    int userId = Convert.ToInt32(_userId);
                    int companyId = Convert.ToInt32(_companyId);

                    var isDeleted = UserCompanyFollowBusiness.Instance.UnfollowUserCompany(userId, companyId);

                    if (isDeleted)
                    {
                        result.Code = 200;
                        result.Message = "Firma takibi başarıyla kaldırıldı.";
                        result.Status = true;
                        result.Response = JsonConvert.SerializeObject(true);
                    }
                    else
                    {
                        result.Code = 404;
                        result.Message = "Takip kaydı bulunamadı veya işlem başarısız.";
                        result.Status = false;
                        result.Response = JsonConvert.SerializeObject(false);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "Bir hata oluştu: " + ex.Message;
                result.Status = false;
                result.Response = null;
            }

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost("AddUserCompanyFollow")]
        public JsonResult AddUserCompanyFollow([FromBody] UserCompanyFollow model)
        {
            ApiResult result = new ApiResult();

            try
            {
                if (model == null || model.UserId <= 0 || model.CompanyId <= 0)
                {
                    result.Code = 400;
                    result.Message = "Eksik veya hatalı parametre.";
                    result.Status = false;
                    result.Response = null;
                }
                else
                {
                    var added = UserCompanyFollowBusiness.Instance.AddUserCompanyFollow(model);

                    if (added != null && added.Id > 0)
                    {
                        result.Code = 200;
                        result.Message = "Takip işlemi başarıyla eklendi.";
                        result.Status = true;
                        result.Response = JsonConvert.SerializeObject(added);
                    }
                    else
                    {
                        result.Code = 500;
                        result.Message = "Takip eklenemedi.";
                        result.Status = false;
                        result.Response = null;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "Bir hata oluştu: " + ex.Message;
                result.Status = false;
                result.Response = null;
            }

            return new JsonResult(result);
        }

        [HttpPost("IsUserFollowingCompany")]
        public string IsUserFollowingCompany([FromBody] List<ServiceParameterObject> parameters)
        {
            ApiResult result = new ApiResult();
            try
            {
                var _userId = parameters.FirstOrDefault(x => x.Key == "_userid")?.Value;
                var _companyId = parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value;

                if (string.IsNullOrEmpty(_userId) || string.IsNullOrEmpty(_companyId))
                {
                    result.Code = 400;
                    result.Message = "Kullanıcı veya firma bilgisi eksik.";
                    result.Status = false;
                }
                else
                {
                    int userId = Convert.ToInt32(_userId);
                    int companyId = Convert.ToInt32(_companyId);

                   
                    bool isFollowed = UserCompanyFollowBusiness.Instance.IsUserFollowingCompany(userId, companyId);

                    result.Code = 200;
                    result.Message = "Takip durumu sorgulandı.";
                    result.Status = true;
                    result.Response = JsonConvert.SerializeObject(isFollowed); 
                }
            }
            catch (Exception ex)
            {
                result.Code = 500;
                result.Message = "Bir hata oluştu: " + ex.Message;
                result.Status = false;
            }

            return JsonConvert.SerializeObject(result);
        }
    }
}

