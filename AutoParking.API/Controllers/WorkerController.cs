using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using AutoParking.Application.DTOs;
using AutoMapper;

namespace AutoParking.API.Controllers
{
    [ApiController]
    [Route("api/v1/autoparks/{autoParkId}/workers")]
    public class WorkersController : ControllerBase
    {
        private readonly IWorkerService _workerService;
        private readonly IMapper _mapper;

        public WorkersController(IWorkerService workerService, IMapper mapper)
        {
            _workerService = workerService;
            _mapper = mapper;
        }

        /// <summary>
        /// Yeni çalışan oluştur
        /// </summary>
        /// <param name="autoParkId">Autopark ID</param>
        /// <param name="workerDto">Çalışan bilgileri</param>
        /// <returns>Oluşturulan çalışanın ID'si</returns>
        [HttpPost]
        public async Task<IActionResult> CreateWorker(string autoParkId, [FromBody] WorkerDto workerDto)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                {
                    return BadRequest("AutoPark ID gereklidir.");
                }

                if (workerDto == null)
                {
                    return BadRequest("Çalışan bilgileri gereklidir.");
                }

                // AutoMapper ile DTO'yu Entity'ye çevir
                var worker = _mapper.Map<Worker>(workerDto);

                // Model validation
                if (string.IsNullOrEmpty(worker.Name))
                {
                    return BadRequest("Çalışan adı gereklidir.");
                }

                if (string.IsNullOrEmpty(worker.Surname))
                {
                    return BadRequest("Çalışan soyadı gereklidir.");
                }

                if (string.IsNullOrEmpty(worker.PhoneNumber))
                {
                    return BadRequest("Telefon numarası gereklidir.");
                }

                // Aynı telefon numarasıyla kayıtlı çalışan var mı kontrol et
                var existingWorker = await _workerService.GetWorkerByPhoneNumber(autoParkId, worker.PhoneNumber);
                if (existingWorker != null)
                {
                    return Conflict("Bu telefon numarası ile kayıtlı çalışan zaten mevcut.");
                }

                var workerId = await _workerService.CreateWorker(autoParkId, worker);

                return CreatedAtAction(
                    nameof(GetWorkerById),
                    new { autoParkId = autoParkId, workerId = workerId },
                    new { id = workerId, message = "Çalışan başarıyla oluşturuldu." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Çalışan oluşturulurken hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Belirli bir çalışanı getir
        /// </summary>
        /// <param name="autoParkId">Autopark ID</param>
        /// <param name="workerId">Çalışan ID</param>
        /// <returns>Çalışan bilgileri</returns>
        [HttpGet("{workerId}")]
        public async Task<IActionResult> GetWorkerById(string autoParkId, string workerId)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                {
                    return BadRequest("AutoPark ID gereklidir.");
                }

                if (string.IsNullOrEmpty(workerId))
                {
                    return BadRequest("Çalışan ID gereklidir.");
                }

                var worker = await _workerService.GetWorkerById(autoParkId, workerId);
                
                if (worker == null)
                {
                    return NotFound("Çalışan bulunamadı.");
                }

                // AutoMapper ile Entity'yi DTO'ya çevir
                var workerDto = _mapper.Map<WorkerDto>(worker);
                return Ok(workerDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Çalışan getirilirken hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Çalışanları ara (query parametrelerine göre)
        /// </summary>
        /// <param name="autoParkId">Autopark ID</param>
        /// <param name="name">İsim filtresi (opsiyonel)</param>
        /// <param name="phoneNumber">Telefon numarası filtresi (opsiyonel)</param>
        /// <param name="page">Sayfa numarası (varsayılan: 1)</param>
        /// <param name="pageSize">Sayfa boyutu (varsayılan: 10)</param>
        /// <returns>Filtrelenmiş çalışan listesi</returns>
        [HttpGet]
        public async Task<IActionResult> GetWorkers(
            string autoParkId,
            [FromQuery] string? name = null,
            [FromQuery] string? phoneNumber = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                {
                    return BadRequest("AutoPark ID gereklidir.");
                }

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                List<Worker> workers;

                // Filtreleme logic
                if (!string.IsNullOrEmpty(phoneNumber))
                {
                    var worker = await _workerService.GetWorkerByPhoneNumber(autoParkId, phoneNumber);
                    workers = worker != null ? new List<Worker> { worker } : new List<Worker>();
                }
                else if (!string.IsNullOrEmpty(name))
                {
                    workers = await _workerService.GetWorkersByName(autoParkId, name);
                }
                else
                {
                    workers = await _workerService.GetAllWorkers(autoParkId);
                }

                // Pagination
                var totalCount = workers.Count;
                var pagedWorkers = workers.ToList();

                // AutoMapper ile Entity listesini DTO listesine çevir
                var workerDtos = _mapper.Map<List<WorkerDto>>(pagedWorkers);

                var response = new
                {
                    data = workerDtos,
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Çalışanlar getirilirken hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Çalışan bilgilerini güncelle
        /// </summary>
        /// <param name="autoParkId">Autopark ID</param>
        /// <param name="workerId">Çalışan ID</param>
        /// <param name="workerDto">Güncellenecek çalışan bilgileri</param>
        /// <returns>Güncelleme sonucu</returns>
        [HttpPut("{workerId}")]
        public async Task<IActionResult> UpdateWorker(string autoParkId, string workerId, [FromBody] WorkerDto workerDto)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                {
                    return BadRequest("AutoPark ID gereklidir.");
                }

                if (string.IsNullOrEmpty(workerId))
                {
                    return BadRequest("Çalışan ID gereklidir.");
                }

                if (workerDto == null)
                {
                    return BadRequest("Çalışan bilgileri gereklidir.");
                }

                // AutoMapper ile DTO'yu Entity'ye çevir
                var worker = _mapper.Map<Worker>(workerDto);

                // Model validation
                if (string.IsNullOrEmpty(worker.Name))
                {
                    return BadRequest("Çalışan adı gereklidir.");
                }

                if (string.IsNullOrEmpty(worker.Surname))
                {
                    return BadRequest("Çalışan soyadı gereklidir.");
                }

                if (string.IsNullOrEmpty(worker.PhoneNumber))
                {
                    return BadRequest("Telefon numarası gereklidir.");
                }

                // Aynı telefon numarasıyla başka çalışan var mı kontrol et (kendisi hariç)
                var existingWorker = await _workerService.GetWorkerByPhoneNumber(autoParkId, worker.PhoneNumber);
                if (existingWorker != null && existingWorker.Id != workerId)
                {
                    return Conflict("Bu telefon numarası ile kayıtlı başka bir çalışan mevcut.");
                }

                var result = await _workerService.UpdateWorker(autoParkId, workerId, worker);

                if (result)
                {
                    return Ok(new { message = "Çalışan başarıyla güncellendi." });
                }

                return NotFound("Güncellenecek çalışan bulunamadı.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Çalışan güncellenirken hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Çalışanı sil
        /// </summary>
        /// <param name="autoParkId">Autopark ID</param>
        /// <param name="workerId">Çalışan ID</param>
        /// <returns>Silme sonucu</returns>
        [HttpDelete("{workerId}")]
        public async Task<IActionResult> DeleteWorker(string autoParkId, string workerId)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                {
                    return BadRequest("AutoPark ID gereklidir.");
                }

                if (string.IsNullOrEmpty(workerId))
                {
                    return BadRequest("Çalışan ID gereklidir.");
                }

                var result = await _workerService.DeleteWorker(autoParkId, workerId);

                if (result)
                {
                    return Ok(new { message = "Çalışan başarıyla silindi." });
                }

                return NotFound("Silinecek çalışan bulunamadı.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Çalışan silinirken hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Autopark'taki toplam çalışan sayısını ve istatistikleri getir
        /// </summary>
        /// <param name="autoParkId">Autopark ID</param>
        /// <returns>Çalışan istatistikleri</returns>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetWorkerStatistics(string autoParkId)
        {
            try
            {
                if (string.IsNullOrEmpty(autoParkId))
                {
                    return BadRequest("AutoPark ID gereklidir.");
                }

                var totalCount = await _workerService.GetWorkerCount(autoParkId);
                
                return Ok(new 
                { 
                    totalWorkers = totalCount,
                    autoParkId = autoParkId,
                    generatedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Çalışan istatistikleri alınırken hata oluştu: {ex.Message}");
            }
        }
    }
}
