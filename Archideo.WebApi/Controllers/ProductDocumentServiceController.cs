using Archideco.CommonObject;
using Archideco.DAL.Entities;
using Archideco.DAL.Business;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductDocumentServiceController : ControllerBase
    {
        private readonly ProductDocumentBusiness productDocumentBusiness = ProductDocumentBusiness.Instance;

        /// <summary>
        /// Ürün dökümanı ekler
        /// </summary>
        [HttpPost("AddProductDocument")]
        public string AddProductDocument(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productid")?.Value;
                var documentUrl = _parameters.FirstOrDefault(x => x.Key == "_documenturl")?.Value;
                var documentName = _parameters.FirstOrDefault(x => x.Key == "_documentname")?.Value;
                var titleTr = _parameters.FirstOrDefault(x => x.Key == "_titleturkish")?.Value;
                var titleEn = _parameters.FirstOrDefault(x => x.Key == "_titleenglish")?.Value;

                if (!int.TryParse(productIdStr, out int productId))
                    return JsonConvert.SerializeObject(new ApiResult() { Code = 400, Status = false, Message = "Geçersiz ürün ID", Response = null });



                var document = new Productdocument()
                {
                    Productid = productId,
                    Documenturl = documentUrl,
                    Documentname = documentName,
                    Titleturkish = titleTr,
                    Titleenglish = titleEn,
                    Createddate = DateTime.Now,
                    Isactive = true
                };

                var inserted = productDocumentBusiness.Add<Productdocument>(document);

                if (inserted != null && inserted.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün dökümanı başarıyla eklendi.",
                        Status = true,
                        Response = JsonConvert.SerializeObject(inserted)
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 500,
                        Message = "Ürün dökümanı eklenemedi.",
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

        /// <summary>
        /// Ürün dökümanını id ile siler
        /// </summary>
        [HttpPost("DeleteProductDocumentById")]
        public string DeleteProductDocumentById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (!int.TryParse(idStr, out int id))
                    return JsonConvert.SerializeObject(new ApiResult() { Code = 400, Status = false, Message = "Geçersiz döküman ID", Response = null });

                var document = productDocumentBusiness.Get<Productdocument>(id);

                if (document != null && document.Id > 0)
                {
                    bool deleted = productDocumentBusiness.Delete<Productdocument>(document);
                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Döküman başarıyla silindi.",
                            Status = true,
                            Response = null
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Döküman silinemedi.",
                            Status = false,
                            Response = null
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Silinecek döküman bulunamadı.",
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

        /// <summary>
        /// Bir ürüne ait dökümanları getirir
        /// </summary>
        [HttpPost("GetDocumentsByProductId")]
        public string GetDocumentsByProductId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productid")?.Value;
                if (!int.TryParse(productIdStr, out int productId))
                    return JsonConvert.SerializeObject(new ApiResult() { Code = 400, Status = false, Message = "Geçersiz ürün ID", Response = null });

                var docs = productDocumentBusiness
                    .GetAll<Productdocument>()
                    .Where(x => x.Productid == productId)
                    .ToList();

                if (docs.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Dökümanlar başarıyla getirildi.",
                        Status = true,
                        Response = JsonConvert.SerializeObject(docs)
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç döküman bulunamadı.",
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
    }
}
    

