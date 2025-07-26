using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces{
    public interface ITokenHandler
    {
        TokenDto CreateAccessToken(int minute, User user);
        string CreateRefreshToken();
    }
}
