using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Application.DTOs;
using System.Text.Json;
using AutoMapper;

namespace AutoParking.API.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AutoParkController : ControllerBase
    {
        private readonly IAutoParkService _autoParkService;
        private readonly IMapper _mapper;

        public AutoParkController(IAutoParkService autoParkService, IMapper mapper)
        {
            _autoParkService = autoParkService;
            _mapper = mapper;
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

            // 3. AutoPark bilgilerini al
            if (!Request.Form.ContainsKey("autoPark"))
            {
                return BadRequest(new { Success = false, Message = "autoPark alanı FormData'da bulunamadı." });
            }

            var autoParkJson = Request.Form["autoPark"].ToString();
            if (string.IsNullOrEmpty(autoParkJson))
            {
                return BadRequest(new { Success = false, Message = "autoPark verisi boş." });
            }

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

            // 4. ✅ WORKER PATTERN İLE TAMAMEN AYNI: Numaralı fotoğraf key'leri
            var parkingLotImages = new List<IFormFile>();
            int imageIndex = 0;
            
            while (true)
            {
                var imageKey = $"parkingLotImage_{imageIndex}";
                if (Request.Form.Files.Any(f => f.Name == imageKey))
                {
                    var imageFile = Request.Form.Files[imageKey];
                    parkingLotImages.Add(imageFile);
                    Console.WriteLine($"✅ ParkingLot Image alındı: {imageKey} -> {imageFile.FileName} ({imageFile.Length} bytes)");
                    imageIndex++;
                }
                else
                {
                    break;
                }
            }
            
            Console.WriteLine($"✅ Toplam ParkingLot Images: {parkingLotImages.Count} dosya");

            // 5. Pricing bilgilerini al
            var pricingJson = Request.Form.ContainsKey("pricing") ? Request.Form["pricing"].ToString() : "[]";
            var pricingData = JsonSerializer.Deserialize<List<PricingDto>>(pricingJson) ?? new List<PricingDto>();

            // 6. Workers bilgilerini al (mevcut worker pattern - aynı)
            var workersJson = Request.Form.ContainsKey("workers") ? Request.Form["workers"].ToString() : "[]";
            var workersInfo = JsonSerializer.Deserialize<List<WorkerDto>>(workersJson) ?? new List<WorkerDto>();

            // Worker dosyalarını topla (mevcut pattern - aynı)
            var workerFiles = new List<IFormFile>();
            for (int i = 0; i < workersInfo.Count; i++)
            {
                var fileKey = $"workerDocument_{i}";
                if (Request.Form.Files.Any(f => f.Name == fileKey))
                {
                    workerFiles.Add(Request.Form.Files[fileKey]);
                    Console.WriteLine($"✅ Worker dosyası alındı: {fileKey}");
                }
                else
                {
                    workerFiles.Add(null);
                }
            }

            // 7. ParkingSpots bilgilerini al
            var parkingSpotsJson = Request.Form.ContainsKey("parkingSpots") ? Request.Form["parkingSpots"].ToString() : "[]";
            var parkingSpotsData = JsonSerializer.Deserialize<List<ParkingSpotDto>>(parkingSpotsJson) ?? new List<ParkingSpotDto>();

            // 8. AutoMapper ile dönüştür
            var autoPark = _mapper.Map<AutoPark>(autoParkData);
            var pricingList = _mapper.Map<List<Pricing>>(pricingData);
            var workers = _mapper.Map<List<Worker>>(workersInfo);
            var parkingSpots = _mapper.Map<List<ParkingSpot>>(parkingSpotsData);

            // 9. ✅ Service'i çağır - Worker pattern ile aynı
            var autoParkId = await _autoParkService.CreateCompleteAutoParkWithToken(
                autoPark,              // Sadece temel bilgiler
                pricingList,           // Subcollection
                workers,               // Subcollection
                parkingSpots,          // Subcollection
                workerFiles,           // Worker dosyaları: workerDocument_X pattern
                parkingLotImages,      // ✅ Parking images: parkingLotImage_X pattern
                token);

            // 10. Başarılı response
            var response = new
            {
                Success = true,
                Message = "Otopark ve tüm bağlı veriler başarıyla oluşturuldu",
                Data = new
                {
                    AutoParkId = autoParkId,
                    CreatedParkingLotImagesCount = parkingLotImages.Count,
                    CreatedPricingCount = pricingList.Count,
                    CreatedWorkerCount = workers.Count,
                    CreatedParkingSpotsCount = parkingSpots.Count,
                    MainImageUrl = parkingLotImages.Count > 0 ? "İlk fotoğraf URL'i backend'den gelecek" : null
                }
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ CreateCompleteAutoPark Hatası: {ex.Message}");
            return BadRequest(new { 
                Success = false, 
                Message = $"Genel hata: {ex.Message}",
                Details = ex.StackTrace
            });
        }
    }


    }
}