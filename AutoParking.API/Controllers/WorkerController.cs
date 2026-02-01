using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Application.DTOs;
using AutoParking.Core.Interfaces;
using AutoMapper;
using System.Security.Claims; // EKLENDİ

namespace AutoParking.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/worker/")]
    public class WorkersController : ControllerBase
    {
        private readonly IWorkerService _workerService;
        private readonly IParkSpotService _parkingSpotService;
        private readonly IAuthUserService _authUserService;
        private readonly IMapper _mapper;

        public WorkersController(IWorkerService workerService, IMapper mapper, IParkSpotService parkingSpotService, IAuthUserService authUserService)
        {
            _workerService = workerService;
            _mapper = mapper;
            _parkingSpotService = parkingSpotService;
            _authUserService = authUserService;
        }

        // --- YARDIMCI METOT ---
        private async Task<string> GetUserIdAsync()
        {
            var userId = User.FindFirst("user_id")?.Value ?? 
                         User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (!string.IsNullOrEmpty(userId)) 
                return userId;

            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var token = authHeader.ToString().Replace("Bearer ", "");
                return await _authUserService.GetUidFromToken(token);
            }
            return "unknown_user";
        }

        [HttpGet("{workerId}/autopark")]
        public async Task<ActionResult<string>> GetAutoParkIdByWorkerId(string workerId)
        {
            try
            {
                var autoParkId = await _workerService.GetAutoParkIdByWorkerId(workerId);
                return Ok(new { AutoParkId = autoParkId }); 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{autoparkId}/get-parkingspots")]
        public async Task<IActionResult> GetParkingSpots(string autoparkId)
        {
            var parkingspots = await _parkingSpotService.GetParkingSpotsByAutoParkIdAsync(autoparkId);
            if(parkingspots == null)
                return NotFound(new { Success = false, Message = "Otoparka ait spot bulunamadı" });

            return Ok(parkingspots);
        }

        [HttpGet("{autoparkId}/{spotId}/get-parkingspots-details")]
        public async Task<IActionResult> GetParkingSpotDetails(string autoparkId, string spotId)
        {
            var parkingspot = await _parkingSpotService.GetParkingSpotByIdAsync(autoparkId, spotId);
            if (parkingspot == null)
                return NotFound(new { Success = false, Message = "Spot bilgilerine erişilemiyor." });

            return Ok(parkingspot);
        }
    }
}