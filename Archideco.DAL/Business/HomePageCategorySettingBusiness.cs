using Archideco.DAL.BaseBusiness;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using System.Linq;

namespace Archideco.DAL.Business
{
    /// <summary>
    /// Ana sayfa kategori slot ayarları (FirstSide, SecondSide vb.)
    /// için veritabanı işlemlerini yönetir.
    /// </summary>
    public class HomePageCategorySettingBusiness : BaseBusiness<HomePageCategorySettingBusiness>
    {


        /// <summary>
        /// DisplayOrder (slot) numarasına göre mevcut ayarı getirir.
        /// (Bu, admin sayfasının mevcut seçimi yüklemesi için kullanılır)
        /// </summary>
        /// <param name="displaySlot">Aranan slot (1, 2, 3, veya 4)</param>
        /// <returns>Bulunan ayar nesnesi veya null.</returns>
        public HomePageCategorySetting GetBySlot(int displaySlot)
        {

            using (var context = new ArchidecoDbContext())
            {
                return context.HomePageCategorySettings
                              .FirstOrDefault(s => s.DisplayOrder == displaySlot);
            }

        }

        /// <summary>
        /// Bir slotun MainCategoryId'sini günceller veya o slot için kayıt yoksa oluşturur.
        /// (Bu, 'SaveSlotSetting' API metodunun asıl işi yapacağı yer)
        /// </summary>
        /// <param name="displaySlot">Güncellenecek slot (1, 2, 3, veya 4)</param>
        /// <param name="mainCategoryId">O slota atanacak YENİ kategori ID'si</param>
        /// <returns>Güncellenen veya yeni oluşturulan ayar nesnesi.</returns>
        /// 
        public HomePageCategorySetting UpdateBySlot(int displaySlot, int mainCategoryId)
        {
            using (var context = new ArchidecoDbContext())
            {
                var setting = context.HomePageCategorySettings
                                     .FirstOrDefault(s => s.DisplayOrder == displaySlot);

                if (setting != null)
                {
                    setting.MainCategoryId = mainCategoryId;
                    context.HomePageCategorySettings.Update(setting);
                }
                else
                {
                    setting = new HomePageCategorySetting
                    {
                        DisplayOrder = displaySlot,
                        MainCategoryId = mainCategoryId
                    };
                    context.HomePageCategorySettings.Add(setting);
                }

                context.SaveChanges();
                return setting;
            }
        }
    }
}