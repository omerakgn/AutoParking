using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using AutoMapper;

namespace AutoParking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParkingSpotController : ControllerBase
    {
        private readonly IParkSpotService _parkSpotService;
        private readonly IMapper _mapper;

        public ParkingSpotController(IParkSpotService parkSpotService, IMapper mapper)
        {
            _parkSpotService = parkSpotService;
            _mapper = mapper;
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
    }
}