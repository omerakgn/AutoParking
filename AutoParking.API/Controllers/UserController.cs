using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Core.Interfaces; // IAuthUserService için
using System.Security.Claims;

namespace AutoParking.API.Controllers
{
    [ApiController]
    [Route("api/v1/businessowner")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        // User Controller içinde token çözümlemek gerekirse diye eklenebilir ama şu an servisi kullanmıyoruz burada
        
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        
        // --- YARDIMCI METOT ---
        // Not: UserController'da Auth servisi inject edilmediği için sadece User.Claims'e bakıyoruz.
        // Eğer token'dan manuel çözmek istersen IAuthUserService inject etmelisin.
        private string GetCurrentUserId()
        {
            return User.FindFirst("user_id")?.Value ?? 
                   User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                   "anonymous";
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateUser(
            [FromForm] UserDto request,
            IFormFile? identityDocument,
            IFormFile? commercialLicense)
        {
            try
            {
                var existingUser = await _userService.CheckFirebaseUserExist(request.Email);
                if (existingUser != null)
                {
                    // UpdateUser için actorUserId parametresi ekledik.
                    // Henüz login olmadığı için "System" veya "Self" diyebiliriz.
                    await _userService.UpdateUser(existingUser.Id, request, existingUser.Id);
                    
                    return Ok(new
                    {
                        message = "Aynı mail adresine sahip kullanıcı bulundu. Kullanıcı bilgileri güncellendi",
                        email = request.Email,
                        isExisted = true,
                    });
                }

                request.IdentityDocument = identityDocument;
                request.CommercialLicense = commercialLicense;
                var userId = await _userService.CreateUser(request);
                return Ok(new { UserId = userId, message = "Kaydınız başarıyla oluşturulmuştur.", isExisted = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            // Buradaki manuel token çözümlemeyi kaldırdım, Service zaten token istemiyor ID istiyor.
            // Güvenlik için [Authorize] eklemen ve GetCurrentUserId() ile kontrol etmen önerilir.
            
            try
            {
                var user = await _userService.GetUserById(id);
                return Ok(user);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser(string userId, [FromBody] UserDto user)
        {
            try
            {
                // İşlemi yapan kişi
                var actorId = GetCurrentUserId();
                if (actorId == "anonymous") actorId = userId; // Fallback

                await _userService.UpdateUser(userId, user, actorId);
                return Ok(new { Message = "User updated successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            try
            {
                var actorId = GetCurrentUserId();
                if (actorId == "anonymous") actorId = userId; 

                await _userService.DeleteUser(userId, actorId);
                return Ok(new { Message = "User deleted successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] UserDto request)
        {
            try
            {
                var user = await _userService.GetUserByEmail(request.Email);
                
                var userDto = new UserDto()
                {
                    Id = user.Id,
                    Email = request.Email,
                    Password = request.Password
                };

                Console.WriteLine("USER DTO :" + userDto.Id + userDto.Email + userDto.Password);
                
                // UpdateAuthenticatedUser loglamayı kendi içinde yapıyor
                await _userService.UpdateAuthenticatedUser(user.Id, userDto);

                return Ok(new { Message = "Şifreniz başarıyla değiştirildi. Giriş yapabilirsiniz" });
            }
            catch (Exception ex)
            {
                  return Conflict(new { 
                    success = false, 
                    error = "Bir hata oluştu. Lütfen tekrar deneyin."
                });
            }
        }
    }
}