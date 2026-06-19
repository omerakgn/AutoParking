using Microsoft.AspNetCore.Mvc;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using Microsoft.Extensions.Configuration;

namespace AutoParking.API.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EarningsController : ControllerBase
    {
        private readonly IEarningsService _earningsService;
        private readonly IFirebaseService _firebaseService;
        private readonly IAuthUserService _authUserService;
        private readonly IConfiguration _configuration;
        private readonly string autoparkCollection;

        public EarningsController(
            IEarningsService earningsService,
            IFirebaseService firebaseService,
            IAuthUserService authUserService,
            IConfiguration configuration)
        {
            _earningsService = earningsService;
            _firebaseService = firebaseService;
            _authUserService = authUserService;
            _configuration = configuration;
            autoparkCollection = _configuration["FbCollectionNames:AutoParkCollection"] ?? "";
        }

        private async Task<string> GetUserIdAsync()
        {
            var userId = User.FindFirst("user_id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId)) return userId;

            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var token = authHeader.ToString().Replace("Bearer ", "");
                return await _authUserService.GetUidFromToken(token);
            }
            return "unknown_user";
        }

        private async Task<bool> IsOwnerAsync(string autoParkId, string uid)
        {
            var autoPark = await _firebaseService.GetDocument<AutoPark>(autoparkCollection, autoParkId);
            return autoPark != null && autoPark.Info.OwnerId == uid;
        }

        [HttpGet("[action]/{autoParkId}")]
        public async Task<IActionResult> Daily(string autoParkId, [FromQuery] DateTime date)
        {
            try
            {
                var uid = await GetUserIdAsync();
                if (!await IsOwnerAsync(autoParkId, uid))
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkın kazanç verilerine erişim yetkiniz yok" });

                var data = await _earningsService.GetDailyAsync(autoParkId, date);
                return Ok(new { Success = true, Data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("[action]/{autoParkId}")]
        public async Task<IActionResult> Monthly(string autoParkId, [FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                var uid = await GetUserIdAsync();
                if (!await IsOwnerAsync(autoParkId, uid))
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkın kazanç verilerine erişim yetkiniz yok" });

                var data = await _earningsService.GetMonthlyAsync(autoParkId, year, month);
                return Ok(new { Success = true, Data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("[action]/{autoParkId}")]
        public async Task<IActionResult> Weekly(string autoParkId, [FromQuery] DateTime weekStart)
        {
            try
            {
                var uid = await GetUserIdAsync();
                if (!await IsOwnerAsync(autoParkId, uid))
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkın kazanç verilerine erişim yetkiniz yok" });

                var data = await _earningsService.GetWeeklyAsync(autoParkId, weekStart);
                return Ok(new { Success = true, Data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}