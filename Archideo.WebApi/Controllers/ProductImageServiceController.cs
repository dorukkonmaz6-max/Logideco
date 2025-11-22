using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductImageServiceController : ControllerBase
    {
            private readonly ProductImageBusiness productImageBusiness = ProductImageBusiness.Instance;

            [HttpPost("AddProductImage")]
            public string AddProductImage(List<ServiceParameterObject> _parameters)
            {
                try
                {
                    var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productid")?.Value;
                    var imageUrl = _parameters.FirstOrDefault(x => x.Key == "_imageurl")?.Value;
                    var imageName = _parameters.FirstOrDefault(x => x.Key == "_imagename")?.Value;
                    var altTextTr = _parameters.FirstOrDefault(x => x.Key == "_alttextturkish")?.Value;
                    var altTextEn = _parameters.FirstOrDefault(x => x.Key == "_alttextenglish")?.Value;

                    if (!int.TryParse(productIdStr, out int productId))
                        return JsonConvert.SerializeObject(new ApiResult() { Code = 400, Status = false, Message = "Geçersiz ürün ID", Response = null });

                    if (string.IsNullOrEmpty(imageUrl))
                        return JsonConvert.SerializeObject(new ApiResult() { Code = 400, Status = false, Message = "Görsel URL boş olamaz", Response = null });

                    var productImage = new Productimage()
                    {
                        Productid = productId,
                        Imageurl = imageUrl,
                        Imagename = imageName,
                        Alttextturkish = altTextTr,
                        Alttextenglish = altTextEn,
                        Createddate = DateTime.Now,
                        Isactive = true,
                        Isprimary = false 
                    };

                    var inserted = productImageBusiness.Add<Productimage>(productImage);

                    if (inserted != null && inserted.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Ürün görseli başarıyla eklendi.",
                            Status = true,
                            Response = JsonConvert.SerializeObject(inserted)
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 500,
                            Message = "Ürün görseli eklenemedi.",
                            Status = false,
                            Response = null
                        });
                    }
                }
                catch (Exception ex)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 500,
                        Message = "Beklenmeyen hata: " + ex.Message,
                        Status = false,
                        Response = null
                    });
                }
            }

            [HttpPost("DeleteImageById")]
            public string DeleteImageById(List<ServiceParameterObject> _parameters)
            {
                try
                {
                    var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                    if (!int.TryParse(idStr, out int id))
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Status = false,
                            Message = "Geçersiz görsel ID",
                            Response = null
                        });
                    }

                    var image = productImageBusiness.Get<Productimage>(id);
                    if (image == null || image.Id <= 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 404,
                            Status = false,
                            Message = "Görsel bulunamadı.",
                            Response = null
                        });
                    }

                    bool deleted = productImageBusiness.Delete<Productimage>(image);
                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Status = true,
                            Message = "Görsel başarıyla silindi.",
                            Response = null
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Status = false,
                            Message = "Silme işlemi başarısız oldu.",
                            Response = null
                        });
                    }
                }
                catch (Exception ex)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 500,
                        Status = false,
                        Message = "Beklenmeyen hata: " + ex.Message,
                        Response = null
                    });
                }
            }

            [HttpPost("GetImagesByProductId")]
            public string GetImagesByProductId(List<ServiceParameterObject> _parameters)
            {
                try
                {
                    var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productid")?.Value;
                    if (!int.TryParse(productIdStr, out int productId))
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Status = false,
                            Message = "Geçersiz ürün ID",
                            Response = null
                        });
                    }

                    var images = productImageBusiness
                        .GetAll<Productimage>()
                        .Where(x => x.Productid == productId)
                        .ToList();

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Status = true,
                        Message = "Görseller getirildi.",
                        Response = JsonConvert.SerializeObject(images)
                    });
                }
                catch (Exception ex)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 500,
                        Status = false,
                        Message = "Beklenmeyen hata: " + ex.Message,
                        Response = null
                    });
                }
            }

    }
}
