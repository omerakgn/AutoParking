using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Core.Interfaces;
using AutoMapper;
using System.Security.Claims; // User.Claims için gerekli

namespace AutoParking.API.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ParkingSpotController : ControllerBase
    {
        private readonly IParkSpotService _parkSpotService;
        private readonly IAuthUserService _authService;
        private readonly IMapper _mapper;

        public ParkingSpotController(IParkSpotService parkSpotService, IMapper mapper, IAuthUserService authService)
        {
            _parkSpotService = parkSpotService;
            _mapper = mapper;
            _authService = authService;
        }

        // --- YARDIMCI METOT (User ID Çözümleme) ---
        // Kod tekrarını önlemek için bu metodu kullanacağız.
        private async Task<string> GetUserIdAsync()
        {
            // 1. Yöntem: Standart Claims üzerinden dene (En hızlısı)
            var userId = User.FindFirst("user_id")?.Value ?? 
                         User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (!string.IsNullOrEmpty(userId)) 
                return userId;

            // 2. Yöntem: Claims boşsa, Authorization Header'dan Token'ı alıp senin Auth servisine çözdür
            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var token = authHeader.ToString().Replace("Bearer ", "");
                return await _authService.GetUidFromToken(token);
            }

            return "unknown_user";
        }

        [HttpPost("{id}/parking-spots/bulk")]
        public async Task<ActionResult> CreateBulkParkingSpots(string id, [FromBody] List<ParkingSpotDto> spotDtos)
        {
            try
            {
                var userId = await GetUserIdAsync(); // Kullanıcıyı bul
                var spots = _mapper.Map<List<ParkingSpot>>(spotDtos);

                // userId parametresini ekledik
                await _parkSpotService.CreateBulkParkingSpotsAsync(id, spots, userId);
                
                return Ok("Toplu park yeri başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/parking-spot/add")]
        public async Task<ActionResult<string>> CreateParkingSpot(string id, [FromBody] ParkingSpotDto spotDto)
        {
            try
            {
                var userId = await GetUserIdAsync(); // Kullanıcıyı bul
                var spot = _mapper.Map<ParkingSpot>(spotDto);

                // userId parametresini ekledik
                var spotId = await _parkSpotService.CreateParkingSpotAsync(id, spot, userId);
                
                return CreatedAtAction(nameof(CreateParkingSpot), new { id = spotId }, spotId);
            }
            catch (Exception ex)
            {
                return BadRequest($"ParkingSpot eklenemedi: {ex.Message}");
            }
        }

        [HttpPut("{autoparkId}/{spotId}/toggle-spot-status")]
        // [FromHeader] parametresini kaldırdım, GetUserIdAsync zaten header'a bakıyor.
        public async Task<IActionResult> ToggleParkingSpotStatus(string spotId, string autoParkId, [FromBody] ParkingSpotEditByWorkerDto parkingspotDto)
        {
            try
            {
                // Token çözümleme işini ortak metoda devrettik
                var workerId = await GetUserIdAsync(); 

                // workerId (userId) parametresini ekledik
                var result = await _parkSpotService.ToggleParkingSpotStatusAsync(autoParkId, spotId, parkingspotDto.IsActive, workerId);

                if (!result) 
                    return BadRequest(new { Success = false, Message = "Spot güncellenemedi" });

                return Ok(new { Success = true, Message = "Spot başarıyla güncellendi" });
            }
            catch (Exception ex)
            {
                // Service artık hata fırlatabilir, yakalamak lazım
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        [HttpDelete("{autoparkId}/{spotId}/delete-rental")]
        public async Task<IActionResult> DeleteCurrentRental(string autoParkId, string spotId)
        {
            try
            {
                var userId = await GetUserIdAsync(); // Kullanıcıyı bul

                // userId parametresini ekledik
                await _parkSpotService.DeleteCurrentRental(autoParkId, spotId, userId);
                
                return Ok(new { Success = true, Message = "Mevcut kiralama başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("{autoparkId}/{spotId}/create-rental-by-worker")]
        public async Task<IActionResult> CreateRental(
            string autoParkId, 
            string spotId, 
            [FromBody] RentalTime request)
        {
            try
            {
                var userId = await GetUserIdAsync(); // Kullanıcıyı bul

                // userId parametresini ekledik
                var rentalId = await _parkSpotService.CreateRentalAsync(
                    autoParkId, 
                    spotId, 
                    request, 
                    userId);

                return Ok(new { id = rentalId, message = "Kiralama başarıyla oluşturuldu." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                // Beklenmedik hatalar için
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}