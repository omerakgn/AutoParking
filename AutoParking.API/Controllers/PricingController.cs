using AutoParking.Application.Interfaces;
using AutoParking.Application.DTOs;
using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;

namespace AutoParking.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/autoparks/{autoParkId}/[Controller]")]
    public class PricingController : ControllerBase
    {
        private readonly IPricingService _pricingService;
        private readonly IMapper _mapper;

        public PricingController(IPricingService pricingService, IMapper mapper)
        {
            _pricingService = pricingService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create(string autoParkId, [FromBody] PricingDto pricingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // AutoMapper ile DTO'yu Entity'ye çevir
            var pricing = _mapper.Map<Pricing>(pricingDto);

            var id = await _pricingService.CreatePricing(autoParkId, pricing);

            return CreatedAtAction(nameof(GetById), new { autoParkId, pricingId = id }, new { id, message = "Fiyatlandırma oluşturuldu." });
        }

        [HttpGet]
        public async Task<IActionResult> GetById(string autoParkId,string pricingId)
        {
            var pricing = await _pricingService.GetPricingById(autoParkId,pricingId);
            
            if (pricing == null)
            {
                return NotFound("Fiyatlandırma bulunamadı.");
            }

            // AutoMapper ile Entity'yi DTO'ya çevir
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

                var result = await _pricingService.DeleteAllPricing(autoParkId);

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