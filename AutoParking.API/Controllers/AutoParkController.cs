using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Application.DTOs;
using System.Text.Json;
namespace AutoParking.API.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AutoParkController : ControllerBase
    {
        private readonly IAutoParkService _autoParkService;

        public AutoParkController(IAutoParkService autoParkService)
        {
            _autoParkService = autoParkService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var autoParks = await _autoParkService.GetAllAutoParks();
                return Ok(autoParks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var autoPark = await _autoParkService.GetAutoPark(id);
                if (autoPark == null)
                    return NotFound("AutoPark not found");
                return Ok(autoPark);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
           
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Create([FromBody] AutoPark autoPark, [FromHeader] string Authorization)
        {
            try
            {
                autoPark.Id = null;
                string token = Authorization.Replace("Bearer ", "");
                var id = await _autoParkService.CreateAutoParkWithToken(autoPark, token);
                return Ok(new { Id = id, Message = "AutoPark created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        
        [HttpPut("[action]/{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] AutoPark autoPark)
        {
            try
            {
                await _autoParkService.UpdateAutoPark(id, autoPark);
                return Ok(new { Message = "AutoPark updated successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("AutoPark not found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        
        [HttpGet("my-parking-lots")]
        public async Task<ActionResult<IEnumerable<AutoPark>>> GetMyParkingLots([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized("Authorization header gerekli");

                // "Bearer " prefix'ini kaldır
                string token = Authorization.Replace("Bearer ", "");

                var parkingLots = await _autoParkService.GetParkingLotsByTokenAsync(token);

                if (!parkingLots.Any())
                    return NotFound("Size ait otopark bulunamadı");

                return Ok(parkingLots);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpPost("create-complete")]
public async Task<IActionResult> CreateCompleteAutoPark()
{
    try
    {
        // 1. Token kontrolü
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            return Unauthorized(new { Success = false, Message = "Authorization header eksik veya hatalı." });
        }
        var token = authHeader.Replace("Bearer ", "");

        // 2. Form kontrolü
        if (Request.Form == null)
        {
            return BadRequest(new { Success = false, Message = "Form verisi bulunamadı." });
        }

        // 3. Form alanları kontrolü
        if (!Request.Form.ContainsKey("autoPark"))
        {
            return BadRequest(new { Success = false, Message = "autoPark alanı FormData'da bulunamadı." });
        }

        var autoParkJson = Request.Form["autoPark"].ToString();
        if (string.IsNullOrEmpty(autoParkJson))
        {
            return BadRequest(new { Success = false, Message = "autoPark verisi boş." });
        }

        // 4. JSON parse kontrolü
        AutoParkRequestDto autoParkData;
        try
        {
            autoParkData = JsonSerializer.Deserialize<AutoParkRequestDto>(autoParkJson);
        }
        catch (JsonException ex)
        {
            return BadRequest(new { Success = false, Message = $"AutoPark JSON parse hatası: {ex.Message}" });
        }

        if (autoParkData?.Info == null)
        {
            return BadRequest(new { Success = false, Message = "AutoPark Info verisi null." });
        }

        // 5. Service kontrolü
        if (_autoParkService == null)
        {
            return StatusCode(500, new { Success = false, Message = "AutoPark service null." });
        }

        // Diğer JSON verilerini parse et
        var pricingJson = Request.Form.ContainsKey("pricing") ? Request.Form["pricing"].ToString() : "[]";
        var workersJson = Request.Form.ContainsKey("workers") ? Request.Form["workers"].ToString() : "[]";
        var parkingSpotsJson = Request.Form.ContainsKey("parkingSpots") ? Request.Form["parkingSpots"].ToString() : "[]";

        var pricingData = JsonSerializer.Deserialize<List<PricingDto>>(pricingJson) ?? new List<PricingDto>();
        var workersInfo = JsonSerializer.Deserialize<List<WorkerDto>>(workersJson) ?? new List<WorkerDto>();
        var parkingSpotsData = JsonSerializer.Deserialize<List<ParkingSpotDto>>(parkingSpotsJson) ?? new List<ParkingSpotDto>();

        // Worker dosyalarını topla
        var workerFiles = new List<IFormFile>();
        for (int i = 0; i < workersInfo.Count; i++)
        {
            var fileKey = $"workerDocument_{i}";
            if (Request.Form.Files.Any(f => f.Name == fileKey))
            {
                workerFiles.Add(Request.Form.Files[fileKey]);
            }
            else
            {
                workerFiles.Add(null);
            }
        }

        // DTO'ları Entity'lere dönüştür
        var autoPark = MapToAutoPark(autoParkData);
        var pricingList = pricingData.Select(MapToPricing).ToList();
        var workers = workersInfo.Select(MapToWorker).ToList();
        var parkingSpots = parkingSpotsData.Select(MapToParkingSpot).ToList();

        // Service'i çağır
        var autoParkId = await _autoParkService.CreateCompleteAutoParkWithToken(
            autoPark, pricingList, workers, parkingSpots, workerFiles, token);

        // Başarılı response
        var response = new
        {
            Success = true,
            Message = "Otopark ve tüm bağlı veriler başarıyla oluşturuldu",
            Data = new
            {
                AutoParkId = autoParkId,
                CreatedPricingCount = pricingList.Count,
                CreatedWorkerCount = workers.Count,
                CreatedParkingSpotsCount = parkingSpots.Count
            }
        };

        return Ok(response);
    }
    catch (NullReferenceException ex)
    {
        return BadRequest(new { 
            Success = false, 
            Message = $"Null reference hatası: {ex.Message}",
            Details = ex.StackTrace
        });
    }
    catch (JsonException ex)
    {
        return BadRequest(new { 
            Success = false, 
            Message = $"JSON parse hatası: {ex.Message}"
        });
    }
    catch (Exception ex)
    {
        return BadRequest(new { 
            Success = false, 
            Message = $"Genel hata: {ex.Message}",
            Details = ex.StackTrace
        });
    }
}

        // Mapping metodları (Controller'ınıza ekleyin)
        private AutoPark MapToAutoPark(AutoParkRequestDto dto)
        {
            return new AutoPark
            {
                Info = new AutoParkInfo
                {
                    Name = dto.Info.Name,
                    Address = dto.Info.Address,
                    Latitude = dto.Info.Latitude,
                    Longitude = dto.Info.Longitude,
                    TotalSpots = dto.Info.TotalSpots,
                    AvailableSpots = dto.Info.AvailableSpots,
                    IsActive = dto.Info.IsActive,
                    HasChargingStation = dto.Info.HasChargingStation,
                    HasBicycleParking = dto.Info.HasBicycleParking,
                    HasCarWash = dto.Info.HasCarWash,
                    HasSecurity = dto.Info.HasSecurity,
                    HasDisabledParking = dto.Info.HasDisabledParking,
                    HasMotorcycleSlot = dto.Info.HasMotorcycleSlot,
                    HasToilet = dto.Info.HasToilet,
                    IsFree = dto.Info.IsFree
                }
            };
        }

        private Pricing MapToPricing(PricingDto dto)
        {
            return new Pricing
            {
                FromHour = dto.FromHour,
                ToHour = dto.ToHour,
                Price = dto.Price
            };
        }

        private Worker MapToWorker(WorkerDto dto)
        {
            return new Worker
            {
                Name = dto.Name,
                Surname = dto.Surname,
                PhoneNumber = dto.PhoneNumber
            };
        }

        private ParkingSpot MapToParkingSpot(ParkingSpotDto dto)
        {
            return new ParkingSpot
            {
                SpotNumber = dto.SpotNumber,
                IsOccupied = dto.IsOccupied,
                IsCharcingStation = dto.IsCharcingStation,
                IsDisabledParking = dto.IsDisabledParking
            };
        }

        
       
    }
} 