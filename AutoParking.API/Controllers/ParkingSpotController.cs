using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace AutoParking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ParkingSpotController : ControllerBase
    {

        private readonly IParkSpotService _parkSpotService;

        public ParkingSpotController(IParkSpotService parkSpotService)
        {
            _parkSpotService = parkSpotService;
        }


        [HttpPost("{id}/parking-spots/bulk")]
        public async Task<ActionResult> CreateBulkParkingSpots(string id, [FromBody] List<ParkingSpot> spots)
        {
            try
            {
                await _parkSpotService.CreateBulkParkingSpotsAsync(id, spots);
                return Ok("Toplu park yeri başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    
        [HttpPost("{id}/parking-spot/add")]
        public async Task<ActionResult<string>> CreateParkingSpot(string id, [FromBody] ParkingSpot spot)
        {
            try
            {
                var spotId = await _parkSpotService.CreateParkingSpotAsync(id, spot);
                return CreatedAtAction(nameof(CreateParkingSpot), new { id = spotId }, spotId);
            }
            catch (Exception ex)
            {
                return BadRequest($"ParkingSpot eklenemedi: {ex.Message}");
            }
        }
        

    }
        
    }
