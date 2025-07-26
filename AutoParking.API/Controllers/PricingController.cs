using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AutoParking.API.Controllers
{


    [ApiController]
    [Route("api/v1/autoparks/{autoParkId}/[Controller]")]
    public class PricingController : ControllerBase
    {
        private readonly IPricingService _pricingService;

        public PricingController(IPricingService pricingService)
        {
            _pricingService = pricingService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(string autoParkId, [FromBody] PricingCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var pricing = new Pricing
            {
                FromHour = request.FromHour,
                ToHour = request.ToHour,
                Price = request.Price
            };


            var id = await _pricingService.CreatePricing(autoParkId, pricing);

            return CreatedAtAction(nameof(GetById), new { autoParkId, pricingId = id }, new { id, message = "Fiyatlandırma oluşturuldu." });
        }

        [HttpGet]
        public async Task<IActionResult> GetById(string autoParkId)
        {
            var pricing = await _pricingService.GetPricingById(autoParkId);
            return Ok(pricing);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(string autoParkId)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                    return BadRequest("AutoPark ID gereklidir.");

                var result = await _pricingService.DeletePricing(autoParkId);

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