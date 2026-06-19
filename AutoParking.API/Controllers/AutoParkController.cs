using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Application.DTOs;
using System.Text.Json;
using AutoMapper;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims; // EKLENDİ
using AutoParking.Core.Interfaces; // IAuthUserService için

namespace AutoParking.API.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AutoParkController : ControllerBase
    {
        private readonly IAutoParkService _autoParkService;
        private readonly ICompleteAutoParkService _completeAutoParkService;
        private readonly IMapper _mapper;
        private readonly IAuthUserService _authUserService; // EKLENDİ

        public AutoParkController(
            IAutoParkService autoParkService, 
            ICompleteAutoParkService completeAutoParkService,
            IMapper mapper,
            IAuthUserService authUserService) // CONSTRUCTOR GÜNCELLENDİ
        {
            _autoParkService = autoParkService;
            _completeAutoParkService = completeAutoParkService;
            _mapper = mapper;
            _authUserService = authUserService;
        }

        // --- YARDIMCI METOT ---
        private async Task<string> GetUserIdAsync()
        {
            // 1. Claims'den dene
            var userId = User.FindFirst("user_id")?.Value ?? 
                         User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (!string.IsNullOrEmpty(userId)) 
                return userId;

            // 2. Token header'dan dene
            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var token = authHeader.ToString().Replace("Bearer ", "");
                return await _authUserService.GetUidFromToken(token);
            }

            return "unknown_user";
        }

        #region Basic AutoPark Operations

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var autoParks = await _autoParkService.GetAllAutoParks();
                foreach (var ap in autoParks)   
                    ap.ApiKey = null;

                return Ok(autoParks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var autoPark = await _autoParkService.GetAutoParkByIdAsync(id);
                if (autoPark == null)
                    return NotFound(new { Success = false, Message = "AutoPark bulunamadı" });
                
                autoPark.ApiKey = null; 

                return Ok(new { Success = true, Data = autoPark });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Create([FromBody] AutoPark autoPark, [FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

                // Servis token alıp kendi içinde UID'yi çözüyor ve log atıyor.
                // Burada ekstra işlem yapmamıza gerek yok.
                string token = Authorization.Replace("Bearer ", "");
                
                autoPark.Id = null;
                var id = await _autoParkService.CreateAutoParkWithToken(autoPark, token);
                
                return Ok(new { 
                    Success = true, 
                    Data = new { Id = id }, 
                    Message = "AutoPark başarıyla oluşturuldu" 
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPut("[action]/{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] AutoPark autoPark, [FromHeader] string Authorization)
        {
            try
            {
                // Authorization header kontrolü ve userId alma işlemi
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

                // Kullanıcı ID'sini çözümle
                string userId = await GetUserIdAsync();

                // userId parametresini ekledik
                await _autoParkService.UpdateAutoPark(id, autoPark, userId);
                
                return Ok(new { Success = true, Message = "AutoPark başarıyla güncellendi" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Success = false, Message = "AutoPark bulunamadı" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpDelete("[action]/{id}")]
        public async Task<IActionResult> Delete(string id, [FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

                // Kullanıcı ID'sini çözümle
                string userId = await GetUserIdAsync();

                // userId parametresini ekledik
                var deleted = await _autoParkService.DeleteAutoPark(id, userId);
                if (!deleted)
                    return NotFound(new { Success = false, Message = "AutoPark bulunamadı" });

                return Ok(new { Success = true, Message = "AutoPark başarıyla silindi" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Success = false, Message = "AutoPark bulunamadı" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("my-parking-lots")]
        public async Task<ActionResult<IEnumerable<AutoPark>>> GetMyParkingLots([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

                string token = Authorization.Replace("Bearer ", "");
                var parkingLots = await _autoParkService.GetParkingLotsByTokenAsync(token);

                if (!parkingLots.Any())
                    return NotFound(new { Success = false, Message = "Size ait otopark bulunamadı" });

                foreach (var ap in parkingLots)  
                    ap.ApiKey = null;

                return Ok(new { Success = true, Data = parkingLots });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = $"Sunucu hatası: {ex.Message}" });
            }
        }

        #endregion

        #region Complete AutoPark Operations (CompleteAutoParkService)

        // CompleteAutoParkService servisinin kodlarını göndermediğin için
        // O servisin imzalarını değiştiremedim (loglama ekleyemedim).
        // Eğer o servisin kodunu gönderirsen ona da AuditLog entegre edebiliriz.
        // Mevcut haliyle controller çağrıları aynı kalıyor.

        [HttpPost("create-complete")]
        public async Task<IActionResult> CreateCompleteAutoPark()
        {
            try
            {
                var result = await _completeAutoParkService.CreateCompleteAsync(Request);
                Console.WriteLine("CONTROLLER DENEMESİ");
                return Ok(new
                {
                    Success = true,
                    Message = "Otopark başarıyla oluşturuldu",
                    Data = new { Id = result }
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "Otopark oluşturulurken sunucu hatası oluştu" });
            }
        }

        [HttpPut("update-complete/{id}")]
        public async Task<IActionResult> UpdateCompleteAutoPark(string id)
        {
            Console.WriteLine("UPDATE ID DEĞERİ : " + Request);
            try
            {
                Console.WriteLine("UPDATE BLOĞUNDA RESULT DEĞERİ : " );
                var result = await _completeAutoParkService.UpdateCompleteAsync(id, Request);

                return Ok(new
                {
                    Success = true,
                    Message = "Otopark başarıyla güncellendi",
                    Data = new { Id = result }
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Success = false, Message = "Otopark bulunamadı" });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "Otopark güncellenirken sunucu hatası oluştu"+ ex.Message });
            }
        }

        [HttpDelete("delete-complete/{id}")]
        public async Task<IActionResult> DeleteCompleteAutoPark(string id)
        {
            try
            {
                await _completeAutoParkService.DeleteCompleteAsync(id, Request);
                
                return Ok(new
                {
                    Success = true,
                    Message = "Otopark başarıyla silindi"
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Success = false, Message = "Otopark bulunamadı" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "Otopark silinirken sunucu hatası oluştu" });
            }
        }

        [HttpGet("get-complete/{id}")]
        public async Task<IActionResult> GetCompleteAutoPark(string id)
        {
            try
            {
                var result = await _completeAutoParkService.GetCompleteAsync(id, Request);

                return Ok(new
                {
                    Success = true,
                    Data = result,
                    Message = "Otopark detayları başarıyla getirildi"
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { Success = false, Message = "Otopark bulunamadı" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        #endregion
    }
}