using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CountryCityDistrictServiceController : ControllerBase
    {
        CountryBusiness countryBusiness = CountryBusiness.Instance;
        CityBusiness cityBusiness = CityBusiness.Instance;
        DistrictBusiness districtBusiness = DistrictBusiness.Instance;


        /// <summary>
        /// Bütün ülkeleri getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllCountries")]
        public string GetAllCountries()
        {
            try
            {
                var countries = countryBusiness.GetAll<Country>().ToList();

                if (countries.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ülkeler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(countries),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç ülke bulunamadı.",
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
                    Message = "Ülkeler getirilirken bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Id'e göre ülke getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCountryById")]
        public string GetCountryById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var country = countryBusiness.Get<Country>(id);

                if (country != null && country.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ülke başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(country),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ülke bulunamadı.",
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
                    Message = "Ülke getirilirken bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Bütün Şehirleri Getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllCities")]
        public string GetAllCities()
        {
            try
            {
                var cities = cityBusiness.GetAll<City>().ToList();

                if (cities.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Şehirler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(cities),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç şehir bulunamadı.",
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
                    Message = "Şehirler getirilirken bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre şehir getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCityById")]
        public string GetCityById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var city = cityBusiness.Get<City>(id);

                if (city != null && city.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Şehir başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(city),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Şehir bulunamadı.",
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
                    Message = "Şehir getirilirken bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Bütün ilçeleri getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllDistricts")]
        public string GetAllDistricts()
        {
            try
            {
                var districts = districtBusiness.GetAll<District>().ToList();

                if (districts.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "İlçeler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(districts),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç ilçe bulunamadı.",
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
                    Message = "İlçeler getirilirken bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Id'e göre ilçe getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetDistrictById")]
        public string GetDistrictById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var district = districtBusiness.Get<District>(id);

                if (district != null && district.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "İlçe başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(district),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "İlçe bulunamadı.",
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
                    Message = "İlçe getirilirken bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
