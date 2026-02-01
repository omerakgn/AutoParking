using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using System.Security.Claims; // EKLENDİ

namespace AutoParking.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/autoparks/{autoParkId}/[Controller]")]
    public class PricingController : ControllerBase
    {
        private readonly IPricingService _pricingService;
        private readonly IMapper _mapper;
        // Eğer IAuthUserService yoksa constructor'a ekle, genelde token çözmek için lazım olur
        // Ama şimdilik sadece Claims'den alacağız.

        public PricingController(IPricingService pricingService, IMapper mapper)
        {
            _pricingService = pricingService;
            _mapper = mapper;
        }

        // --- YARDIMCI METOT ---
        private string GetUserId()
        {
            return User.FindFirst("user_id")?.Value ?? 
                   User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
                   "unknown";
        }

        [HttpPost]
        public async Task<IActionResult> Create(string autoParkId, [FromBody] PricingDto pricingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var pricing = _mapper.Map<Pricing>(pricingDto);
            
            // userId gönderiyoruz
            var id = await _pricingService.CreatePricing(autoParkId, pricing, GetUserId());

            return CreatedAtAction(nameof(GetById), new { autoParkId, pricingId = id }, new { id, message = "Fiyatlandırma oluşturuldu." });
        }

        [HttpGet]
        public async Task<IActionResult> GetById(string autoParkId,string pricingId)
        {
            var pricing = await _pricingService.GetPricingById(autoParkId,pricingId);
            
            if (pricing == null)
                return NotFound("Fiyatlandırma bulunamadı.");

            var pricingDto = _mapper.Map<PricingDto>(pricing);
            return Ok(pricingDto);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(string autoParkId)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                    return BadRequest("AutoPark ID gereklidir.");

                // userId gönderiyoruz
                var result = await _pricingService.DeleteAllPricing(autoParkId, GetUserId());

                if (result)
                    return Ok(new { message = "Fiyatlandırma başarıyla silindi." });

                return NotFound("Fiyatlandırma bulunamadı.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fiyatlandırma silinirken hata oluştu: {ex.Message}");
            }
        }
    }
}