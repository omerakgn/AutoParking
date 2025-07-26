using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace AutoParking.API.Controllers
{
    [ApiController]
    [Route("api/v1/businessowner")]

    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateUser
        (
        [FromForm] UserDto request,
        IFormFile? identityDocument,
        IFormFile? commercialLicense)
        {
            try
            {
                var existingUser = await _userService.CheckFirebaseUserExist(request.Email);
                if (existingUser != null)
                {
                    await _userService.UpdateUser(existingUser.Id,request);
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
                return Ok(new { UserId = userId, message = "Kaydınız başarıyla oluşturulmuştur.",isExisted = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUser()
        {

            var token = Request.Headers["Authorization"].ToString();

            if (!string.IsNullOrEmpty(token) && token.StartsWith("Bearer "))
            {

                var actualToken = token.Substring("Bearer ".Length).Trim();


                token = actualToken;
            }

            try
            {
                var user = await _userService.GetUserByFirebaseToken(token);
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
                await _userService.UpdateUser(userId, user);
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
                await _userService.DeleteUser(userId);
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
               
                
                // Şifreyi güncelle
                var userDto = new UserDto()
                {
                    Id = user.Id,
                    Email = request.Email,
                    Password = request.Password
                };

                Console.WriteLine("USER DTO :" + userDto.Id + userDto.Email + userDto.Password);
                await _userService.UpdateAuthenticatedUser(user.Id, userDto);


                return Ok(new { Message = "Şifreniz başarıyla değiştirildi. Giriş yapabilirsiniz" });
            }
            catch (Exception ex)
            {
              
                  return Conflict(new { 
                    success = false, 
                    error = "Bir hata oluştu. Lütfen tekrar deneyin.",
                   
                });
            }

            }
            
    }
} 