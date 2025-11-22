using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserListServiceController : ControllerBase
    {
        UserListBusiness userListBusiness = UserListBusiness.Instance;

        /// <summary>
        /// Kullanıcının listesine ürün ekler. Liste yoksa oluşturur.
        /// </summary>
        [HttpPost("AddProductToUserList")]
        public string AddProductToUserList(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userId")?.Value;
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;
                var listName = _parameters.FirstOrDefault(x => x.Key == "_listName")?.Value;

                if (string.IsNullOrWhiteSpace(userIdStr) || string.IsNullOrWhiteSpace(productIdStr) || string.IsNullOrWhiteSpace(listName))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_userId, _productId, _listName).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var userId = Convert.ToInt32(userIdStr);
                var productId = Convert.ToInt32(productIdStr);

                var result = userListBusiness.AddProductToUserList(userId, productId, listName);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün listeye başarıyla eklendi.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Ürün listeye eklenemedi. Bu ürün zaten listede mevcut veya kullanıcı/ürün bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Ürün eklenirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Kullanıcının belirli bir listesindeki tüm ürünleri getirir
        /// </summary>
        [HttpPost("GetProductsInUserList")]
        public string GetProductsInUserList(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userId")?.Value;
                var listName = _parameters.FirstOrDefault(x => x.Key == "_listName")?.Value;

                if (string.IsNullOrWhiteSpace(userIdStr) || string.IsNullOrWhiteSpace(listName))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_userId, _listName).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var userId = Convert.ToInt32(userIdStr);
                var products = userListBusiness.GetProductsInUserList(userId, listName);

                if (products != null && products.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürünler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(products),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Bu listede hiç ürün bulunamadı.",
                    Response = "[]",
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Ürünler getirilirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Kullanıcının listesinden ürün siler
        /// </summary>
        [HttpPost("RemoveProductFromUserList")]
        public string RemoveProductFromUserList(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userId")?.Value;
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;
                var listName = _parameters.FirstOrDefault(x => x.Key == "_listName")?.Value;

                if (string.IsNullOrWhiteSpace(userIdStr) || string.IsNullOrWhiteSpace(productIdStr) || string.IsNullOrWhiteSpace(listName))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_userId, _productId, _listName).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var userId = Convert.ToInt32(userIdStr);
                var productId = Convert.ToInt32(productIdStr);

                var result = userListBusiness.RemoveProductFromUserList(userId, productId, listName);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün listeden başarıyla silindi.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Ürün listede bulunamadı veya liste mevcut değil.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Ürün silinirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Kullanıcının listesini ve/veya listedeki ürünleri günceller
        /// </summary>
        [HttpPost("UpdateProductInUserList")]
        public string UpdateProductInUserList(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userId")?.Value;
                var listIdStr = _parameters.FirstOrDefault(x => x.Key == "_listId")?.Value;
                var newListName = _parameters.FirstOrDefault(x => x.Key == "_newListName")?.Value;
                var oldProductIdStr = _parameters.FirstOrDefault(x => x.Key == "_oldProductId")?.Value;
                var newProductIdStr = _parameters.FirstOrDefault(x => x.Key == "_newProductId")?.Value;

                if (string.IsNullOrWhiteSpace(userIdStr) || string.IsNullOrWhiteSpace(listIdStr) || string.IsNullOrWhiteSpace(newListName))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_userId, _listId, _newListName).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var userId = Convert.ToInt32(userIdStr);
                var listId = Convert.ToInt32(listIdStr);

                int? oldProductId = null;
                int? newProductId = null;

                if (!string.IsNullOrWhiteSpace(oldProductIdStr))
                    oldProductId = Convert.ToInt32(oldProductIdStr);

                if (!string.IsNullOrWhiteSpace(newProductIdStr))
                    newProductId = Convert.ToInt32(newProductIdStr);

                var result = userListBusiness.UpdateProductInUserList(userId, listId, newListName, oldProductId, newProductId);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Liste başarıyla güncellendi.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Liste bulunamadı veya güncelleme başarısız oldu.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Liste güncellenirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Kullanıcının tüm listelerini ve her listedeki ürünleri getirir
        /// </summary>
        [HttpPost("GetAllUserLists")]
        public string GetAllUserLists(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userId")?.Value;

                if (string.IsNullOrWhiteSpace(userIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "_userId parametresi eksik.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var userId = Convert.ToInt32(userIdStr);
                var userLists = userListBusiness.GetAllUserLists(userId);

                if (userLists != null && userLists.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kullanıcının listeleri başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(userLists),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Kullanıcının hiç listesi bulunamadı.",
                    Response = "[]",
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Listeler getirilirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
        [HttpPost("DeleteUserList")]
        public string DeleteUserList(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userId")?.Value;
                var listName = _parameters.FirstOrDefault(x => x.Key == "_listName")?.Value;

                if (string.IsNullOrWhiteSpace(userIdStr) || string.IsNullOrWhiteSpace(listName))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_userId, _listName).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var userId = Convert.ToInt32(userIdStr);
                var result = userListBusiness.DeleteUserList(userId, listName);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Liste başarıyla silindi.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Liste bulunamadı veya silinemiyor.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Liste silinirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("CreateUserList")]
        public string CreateUserList(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var userIdStr = _parameters.FirstOrDefault(x => x.Key == "_userId")?.Value;
                var listName = _parameters.FirstOrDefault(x => x.Key == "_listName")?.Value;

                if (string.IsNullOrWhiteSpace(userIdStr) || string.IsNullOrWhiteSpace(listName))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_userId, _listName).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var userId = Convert.ToInt32(userIdStr);
                var result = userListBusiness.CreateUserList(userId, listName);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Liste başarıyla oluşturuldu.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Liste oluşturulamadı. Bu isimde bir liste zaten mevcut veya kullanıcı bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Liste oluşturulurken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}