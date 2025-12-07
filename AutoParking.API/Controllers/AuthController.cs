using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using AutoParking.Core.Interfaces;

namespace AutoParking.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

// AuthController.cs - Login metodunu güncelleyin

    [HttpPost("[action]")]
    public async Task<IActionResult> Login([FromBody] UserDto userDto)
    {

        var result = await _authService.AuthenticateAsync(userDto.Email, userDto.Password);

        if (!result.Success)
        {
            return Unauthorized(new { 
                error = "Geçersiz kullanıcı adı veya şifre",
                message = "E-posta veya şifre hatalı. Lütfen bilgilerinizi kontrol edin.",
                success = false
            });
        }

        if (result.IsFirstLogin)
        {
            return Ok(new
            {
                success = true,
                token = result.Token,
                isFirstLogin = true,
                tokenType = "temporary",
                expiresIn = 900,
                allowedActions = new[] { "change-password", "logout" },
                message = "İlk giriş tespit edildi. Şifrenizi değiştirmeniz gerekmektedir.",
                role = result.Role
            });
        }

        return Ok(new
        {
            success = true,
            token = result.Token,
            isFirstLogin = false,
            tokenType = "access",
            message = "Giriş başarıyla tamamlandı",
            role =  result.Role
        });
    }
            
        }
}