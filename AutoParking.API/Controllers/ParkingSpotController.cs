using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Core.Interfaces;
using AutoMapper;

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

        [HttpPost("{id}/parking-spots/bulk")]
        public async Task<ActionResult> CreateBulkParkingSpots(string id, [FromBody] List<ParkingSpotDto> spotDtos)
        {
            try
            {
                // AutoMapper ile DTO listesini Entity listesine çevir
                var spots = _mapper.Map<List<ParkingSpot>>(spotDtos);

                await _parkSpotService.CreateBulkParkingSpotsAsync(id, spots);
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
                // AutoMapper ile DTO'yu Entity'ye çevir
                var spot = _mapper.Map<ParkingSpot>(spotDto);

                var spotId = await _parkSpotService.CreateParkingSpotAsync(id, spot);
                return CreatedAtAction(nameof(CreateParkingSpot), new { id = spotId }, spotId);
            }
            catch (Exception ex)
            {
                return BadRequest($"ParkingSpot eklenemedi: {ex.Message}");
            }
        }

        [HttpPut("{autoparkId}/{spotId}/toggle-spot-status")]

        public async Task<IActionResult> ToggleParkingSpotStatus(string spotId, string autoParkId, [FromHeader] string Authorization, [FromBody] ParkingSpotEditByWorkerDto parkingspotDto)
        {
            if (string.IsNullOrEmpty(Authorization))
                return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

            string token = Authorization.Replace("Bearer ", "");
            var workerId = await _authService.GetUidFromToken(token);

            var result = await _parkSpotService.ToggleParkingSpotStatusAsync(autoParkId, spotId, parkingspotDto.IsActive);


            if (!result) // service false döndürürse hata fırlatabilir
                return BadRequest(new { Success = false, Message = "Spot güncellenemedi" });

            return Ok(new { Success = true, Message = "Spot başarıyla güncellendi" });


        }
        [HttpDelete("{autoparkId}/{spotId}/delete-rental")]
        public async Task<IActionResult> DeleteCurrentRental(string autoParkId, string spotId)
        {
            try
            {
                await _parkSpotService.DeleteCurrentRental(autoParkId, spotId);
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
            var rentalId = await _parkSpotService.CreateRentalAsync(
                autoParkId, 
                spotId, 
                request);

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
    }
        
    }
}