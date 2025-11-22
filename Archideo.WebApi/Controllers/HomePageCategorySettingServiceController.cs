using System;
using System.Collections.Generic;
using System.Linq;
using Archideco.CommonObject; // ServiceParameterObject ve ApiResult için
using Archideco.DAL.Business; // HomePageCategorySettingBusiness için
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HomePageCategorySettingServiceController : ControllerBase
    {
        // 1. Business katmanını singleton olarak çağırıyoruz
        HomePageCategorySettingBusiness settingBusiness = HomePageCategorySettingBusiness.Instance;

        /// <summary>
        /// Bir ana sayfa slotunun (1-4) hangi kategoriye bağlı olduğunu günceller.
        /// (Bu senin istediğin 'update' metodu)
        /// </summary>
        [HttpPost("SaveSlotSetting")]
        public string SaveSlotSetting([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
                // 2. Parametreleri al
                var slotStr = _parameters.FirstOrDefault(x => x.Key == "_displaySlot")?.Value;
                var catIdStr = _parameters.FirstOrDefault(x => x.Key == "_categoryId")?.Value;

                // 3. GÜVENLİ KONTROL (int.TryParse)
                if (!int.TryParse(slotStr, out int displaySlot) || !int.TryParse(catIdStr, out int categoryId))
                {
                    // Parametreler 'int'e çevrilemezse (null, boş, "abc" vb.)
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Geçersiz veya eksik parametre. _displaySlot ve _categoryId sayısal olmalıdır.",
                        Status = false
                    });
                }

                // Buradan sonra 'displaySlot' ve 'categoryId' geçerli birer 'int'tir.

                // 4. İŞİ BUSINESS KATMANINA YÖNLENDİR
                // (Bu metot "Get-then-Update" mantığıyla çalışır)
                var updatedSetting = settingBusiness.UpdateBySlot(displaySlot, categoryId);

                // 5. Başarı cevabını döndür
                if (updatedSetting != null && updatedSetting.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Ana sayfa ayarı başarıyla güncellendi.",
                        Response = JsonConvert.SerializeObject(updatedSetting),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 400,
                    Message = "Güncelleme işlemi başarısız oldu.",
                    Status = false
                });
            }
            catch (Exception ex)
            {
                // 6. Hata cevabını döndür
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (SaveSlotSetting): " + ex.Message,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Slota (DisplayOrder) göre mevcut ayarı getirir.
        /// (Bu, admin panelinin o anki seçimi yüklemesi için GEREKLİDİR)
        /// </summary>
        [HttpPost("GetSlotSetting")]
        public string GetSlotSetting([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
                // 1. Parametreyi al
                var slotStr = _parameters.FirstOrDefault(x => x.Key == "_displaySlot")?.Value;

                // 2. GÜVENLİ KONTROL (int.TryParse)
                if (!int.TryParse(slotStr, out int displaySlot))
                {
                    // Parametre 'int'e çevrilemezse
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Geçersiz veya eksik parametre: _displaySlot sayısal olmalıdır.",
                        Status = false
                    });
                }

                // Buradan sonra 'displaySlot' geçerli bir 'int'tir.

                // 3. İŞİ BUSINESS KATMANINA YÖNLENDİR
                var setting = settingBusiness.GetBySlot(displaySlot);

                // 4. Başarı cevabını döndür
                if (setting != null && setting.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Ayar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(setting),
                        Status = true
                    });
                }

                // 5. "Bulunamadı" cevabını döndür
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 400, // 404 (Not Found) de olabilir
                    Message = "Bu slota ait ayar bulunamadı.",
                    Status = false
                });
            }
            catch (Exception ex)
            {
                // 6. Hata cevabını döndür
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (GetSlotSetting): " + ex.Message,
                    Status = false
                });
            }
        }
    }
}