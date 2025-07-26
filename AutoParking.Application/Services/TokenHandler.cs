using AutoParking.Application.DTOs;
using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AutoParking.Application.Services
{
    public class TokenHandler: ITokenHandler{

        private readonly IConfiguration _config;
        public TokenHandler(IConfiguration configuration)
        {
            _config = configuration;
        }

        public TokenDto CreateAccessToken(int minute, User user){

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtKey =_config["Jwt:Key"] ?? throw new System.ArgumentNullException("Jwt:Key");
            var _issuer = _config["Jwt:Issuer"] ?? throw new System.ArgumentNullException("Jwt:Issuer");
            var _audience = _config["Jwt:Audience"] ?? throw new System.ArgumentNullException("Jwt:Audience");
            var key = Encoding.UTF8.GetBytes(jwtKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            TokenDto tokenDto = new (){
                AccessToken = tokenHandler.WriteToken(token),
                Expiration =  DateTime.UtcNow.AddMinutes(minute),
                RefreshToken = CreateRefreshToken()

            };
            
            return tokenDto;
        }
        public string CreateRefreshToken(){
            
             byte[] number = new byte[32];
            using RandomNumberGenerator random = RandomNumberGenerator.Create();
            random.GetBytes(number);
            return Convert.ToBase64String(number);
        }
    }



}