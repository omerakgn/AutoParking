using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Application.DTOs;
using System.Text.Json;
using AutoMapper;
using System.ComponentModel.DataAnnotations;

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

        public AutoParkController(
            IAutoParkService autoParkService, 
            ICompleteAutoParkService completeAutoParkService,
            IMapper mapper)
        {
            _autoParkService = autoParkService;
            _completeAutoParkService = completeAutoParkService;
            _mapper = mapper;
        }

        #region Basic AutoPark Operations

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

                autoPark.Id = null;
                string token = Authorization.Replace("Bearer ", "");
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
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

                await _autoParkService.UpdateAutoPark(id, autoPark);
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

                var deleted = await _autoParkService.DeleteAutoPark(id);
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
                // Logging yapılabilir burada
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
                return StatusCode(500, new { Success = false, Message = "Otopark güncellenirken sunucu hatası oluştu" });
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
                return StatusCode(500, new { Success = false, Message = "Otopark detayları getirilirken sunucu hatası oluştu" });
            }
        }

        #endregion

        /*#region Additional AutoPark Operations

        [HttpGet("active-parking-lots")]
        public async Task<ActionResult<IEnumerable<AutoPark>>> GetMyActiveParkingLots([FromHeader] string Authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(Authorization))
                    return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

                string token = Authorization.Replace("Bearer ", "");
                var activeParkingLots = await _autoParkService.GetActiveParkingLotsByTokenAsync(token);

                if (!activeParkingLots.Any())
                    return NotFound(new { Success = false, Message = "Size ait aktif otopark bulunamadı" });

                return Ok(new { Success = true, Data = activeParkingLots });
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

        [HttpGet("by-city/{city}")]
        public async Task<ActionResult<IEnumerable<AutoPark>>> GetAutoParksByCity(string city)
        {
            try
            {
                var autoParks = await _autoParkService.GetAutoParksByCity(city);

                if (!autoParks.Any())
                    return NotFound(new { Success = false, Message = $"{city} şehrinde otopark bulunamadı" });

                return Ok(new { Success = true, Data = autoParks });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<AutoPark>>> GetActiveAutoParks()
        {
            try
            {
                var activeAutoParks = await _autoParkService.GetAutoParksByStatus(true);
                return Ok(new { Success = true, Data = activeAutoParks });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost("search")]
        public async Task<ActionResult<IEnumerable<AutoPark>>> SearchAutoParks([FromBody] Dictionary<string, object> searchCriteria)
        {
            try
            {
                var autoParks = await _autoParkService.SearchAutoParks(searchCriteria);
                return Ok(new { Success = true, Data = autoParks });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        #endregion*/


    }
}