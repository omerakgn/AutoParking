using Microsoft.AspNetCore.Mvc;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using AutoParking.Application.DTOs;
using System.Security.Claims;
using AutoParking.Core.Interfaces;
using AutoParking.API.Filters;
using AutoParking.Core.Entities;

namespace AutoParking.API.Controllers
{
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ParkingSessionController : ControllerBase
    {
        private readonly IParkingSessionService _parkingSessionService;
        private readonly IPaymentService _paymentService;
        private readonly IAuthUserService _authUserService;

        public ParkingSessionController(
            IParkingSessionService parkingSessionService,
            IPaymentService paymentService,
            IAuthUserService authUserService)
        {
            _parkingSessionService = parkingSessionService;
            _paymentService = paymentService;
            _authUserService = authUserService;
        }

        // --- YARDIMCI METOT (AutoParkController ile aynı desen) ---
        private async Task<string> GetUserIdAsync()
        {
            var userId = User.FindFirst("user_id")?.Value ??
                         User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userId))
                return userId;

            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var token = authHeader.ToString().Replace("Bearer ", "");
                return await _authUserService.GetUidFromToken(token);
            }

            return "unknown_user";
        }
        // Otopark tarafına dönmeden önce kullanıcı (user) ödeme kimliğini gizler.
        // PaidByType "user" ise PaidById null yapılır; worker bilgisi korunur.
        private static IEnumerable<ParkingSession> MaskUserPaymentIds(IEnumerable<ParkingSession> sessions)
        {
            foreach (var s in sessions)
            {
                if (s.PaidByType == "user")
                    s.PaidById = null;
            }
            return sessions;
        }

        // --- KAMERA GİRİŞİ (API key) ---
        [AllowAnonymous]
        [CameraApiKey]
        [HttpPost("[action]")]
        public async Task<IActionResult> Entry([FromBody] SessionEntryDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.AutoParkId) || string.IsNullOrEmpty(dto.PlateNumber))
                    return BadRequest(new { Success = false, Message = "AutoParkId ve PlateNumber zorunludur" });

                // Kamera: method sabit "camera", workerId yok
                var sessionId = await _parkingSessionService.CreateSessionAsync(
                    dto.AutoParkId, dto.PlateNumber, "camera", null);

                return Ok(new { Success = true, Data = new { SessionId = sessionId }, Message = "Araç girişi kaydedildi" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Success = false, Message = ex.Message }); // araç zaten aktif
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // --- KAMERA ÇIKIŞI (API key) ---
        [AllowAnonymous]
        [CameraApiKey]
        [HttpPost("[action]")]
        public async Task<IActionResult> Exit([FromBody] SessionExitDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.AutoParkId) || string.IsNullOrEmpty(dto.PlateNumber))
                    return BadRequest(new { Success = false, Message = "AutoParkId ve PlateNumber zorunludur" });

                // Kamera: method sabit "camera", workerId yok
                var session = await _parkingSessionService.RegisterExitAsync(
                    dto.AutoParkId, dto.PlateNumber, "camera", null);

                return Ok(new { Success = true, Data = session, Message = "Araç çıkışı kaydedildi, ücret hesaplandı" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message }); // pricing yok
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
        // --- MANUEL GİRİŞ (çalışan/sahip — Firebase token + yetki) ---
        [HttpPost("[action]")]
        public async Task<IActionResult> ManualEntry([FromBody] ManualEntryDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.AutoParkId) || string.IsNullOrEmpty(dto.PlateNumber))
                    return BadRequest(new { Success = false, Message = "AutoParkId ve PlateNumber zorunludur" });

                // İşlemi yapan = token'dan gelen kişi
                var uid = await GetUserIdAsync();

                // YETKİ: sadece sahip veya bu otoparkta tanımlı çalışan
                var authorized = await _parkingSessionService.IsOwnerOrWorkerAsync(dto.AutoParkId, uid);
                if (!authorized)
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkta işlem yapma yetkiniz yok" });

                // Aynı servis metodu; method "manual", workerId = token'dan gelen uid
                var sessionId = await _parkingSessionService.CreateSessionAsync(
                    dto.AutoParkId, dto.PlateNumber, "manual", uid);

                return Ok(new { Success = true, Data = new { SessionId = sessionId }, Message = "Araç girişi (manuel) kaydedildi" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Success = false, Message = ex.Message }); // araç zaten aktif
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // --- MANUEL ÇIKIŞ (çalışan/sahip — Firebase token + yetki) ---
        [HttpPost("[action]")]
        public async Task<IActionResult> ManualExit([FromBody] ManualExitDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.AutoParkId) || string.IsNullOrEmpty(dto.PlateNumber))
                    return BadRequest(new { Success = false, Message = "AutoParkId ve PlateNumber zorunludur" });

                // İşlemi yapan = token'dan gelen kişi
                var uid = await GetUserIdAsync();

                // YETKİ: sadece sahip veya bu otoparkta tanımlı çalışan
                var authorized = await _parkingSessionService.IsOwnerOrWorkerAsync(dto.AutoParkId, uid);
                if (!authorized)
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkta işlem yapma yetkiniz yok" });

                // Aynı servis metodu; method "manual", workerId = token'dan gelen uid
                var session = await _parkingSessionService.RegisterExitAsync(
                    dto.AutoParkId, dto.PlateNumber, "manual", uid);

                return Ok(new { Success = true, Data = session, Message = "Araç çıkışı (manuel) kaydedildi, ücret hesaplandı" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message }); // pricing yok
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
        // --- YOL 1: Mobil kullanıcı online ödeme (POS sonrası) ---
        [HttpPost("[action]")]
        public async Task<IActionResult> PayOnline([FromBody] PaymentRequestDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.AutoParkId) || string.IsNullOrEmpty(dto.PlateNumber))
                    return BadRequest(new { Success = false, Message = "AutoParkId ve PlateNumber zorunludur" });

                // Ödeyen = token'dan gelen kullanıcı (body'den DEĞİL)
                var userId = await GetUserIdAsync();

                // TODO: Sanal POS ödemesi burada/öncesinde yapılacak.
                // POS başarılı dönmeden aşağıdaki satıra GELİNMEMELİ.

                var session = await _paymentService.PayOnlineAsync(dto.AutoParkId, dto.PlateNumber, userId);

                return Ok(new { Success = true, Data = session, Message = "Online ödeme tamamlandı" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // --- YOL 2: Çalışan/sahip fiziksel tahsilat onayı ---
        [HttpPost("[action]")]
        public async Task<IActionResult> ConfirmCashPayment([FromBody] CashPaymentDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.AutoParkId) || string.IsNullOrEmpty(dto.PlateNumber))
                    return BadRequest(new { Success = false, Message = "AutoParkId ve PlateNumber zorunludur" });

                // Onaylayan = token'dan gelen çalışan/sahip
                var collectorUserId = await GetUserIdAsync();

                // YETKİ: sadece sahip veya bu otoparkta tanımlı çalışan onaylayabilir
                var authorized = await _parkingSessionService.IsOwnerOrWorkerAsync(dto.AutoParkId, collectorUserId);
                if (!authorized)
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkta ödeme onaylama yetkiniz yok" });

                var session = await _paymentService.ConfirmCashPaymentAsync(
                    dto.AutoParkId, dto.PlateNumber, collectorUserId, dto.PaymentMethod);

                return Ok(new { Success = true, Data = session, Message = "Tahsilat onaylandı" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Success = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // --- AKTİF OTURUM SORGULAMA (yetki kontrollü) ---
        [HttpGet("[action]/{autoParkId}")]
        public async Task<IActionResult> Active(string autoParkId, [FromQuery] string plate)
        {
            try
            {
                if (string.IsNullOrEmpty(plate))
                    return BadRequest(new { Success = false, Message = "plate parametresi zorunludur" });

                var uid = await GetUserIdAsync();
                var authorized = await _parkingSessionService.IsOwnerOrWorkerAsync(autoParkId, uid);
                if (!authorized)
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkın verilerine erişim yetkiniz yok" });

                var session = await _parkingSessionService.GetActiveSessionAsync(autoParkId, plate);
                if (session == null)
                    return NotFound(new { Success = false, Message = "Aktif oturum bulunamadı" });

                return Ok(new { Success = true, Data = session });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // --- OTOPARKIN TÜM OTURUMLARI (yetki kontrollü) ---
        [HttpGet("[action]/{autoParkId}")]
        public async Task<IActionResult> Sessions(string autoParkId)
        {
            try
            {
                var uid = await GetUserIdAsync();
                var authorized = await _parkingSessionService.IsOwnerOrWorkerAsync(autoParkId, uid);
                if (!authorized)
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkın verilerine erişim yetkiniz yok" });

            var sessions = await _parkingSessionService.GetSessionsAsync(autoParkId);
            return Ok(new { Success = true, Data = MaskUserPaymentIds(sessions) });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // --- AKTİF ARAÇ LİSTESİ (sahip + çalışan) ---
        [HttpGet("[action]/{autoParkId}")]
        public async Task<IActionResult> ActiveVehicles(string autoParkId)
        {
            try
            {
                var uid = await GetUserIdAsync();
                if (!await _parkingSessionService.IsOwnerOrWorkerAsync(autoParkId, uid)){
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkın verilerine erişim yetkiniz yok" });
                }
                
                var sessions = await _parkingSessionService.GetActiveSessionsAsync(autoParkId);
                return Ok(new { Success = true, Data = MaskUserPaymentIds(sessions) });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // --- TARİH BAZLI OTURUM LİSTESİ (sadece sahip) ---
        // date verilirse o gün; year+month verilirse o ay. TR tarihine göre.
        [HttpGet("[action]/{autoParkId}")]
        public async Task<IActionResult> SessionsByDate(
            string autoParkId,
            [FromQuery] DateTime? date,
            [FromQuery] int? year,
            [FromQuery] int? month)
        {
            try
            {
                var uid = await GetUserIdAsync();
                if (!await _parkingSessionService.IsOwnerAsync(autoParkId, uid))
                    return StatusCode(403, new { Success = false, Message = "Bu otoparkın verilerine erişim yetkiniz yok" });

                DateTime startTr, endTr;

                if (date.HasValue)
                {
                    startTr = date.Value.Date;
                    endTr = startTr.AddDays(1);
                }
                else if (year.HasValue && month.HasValue)
                {
                    startTr = new DateTime(year.Value, month.Value, 1, 0, 0, 0);
                    endTr = startTr.AddMonths(1);
                }
                else
                {
                    return BadRequest(new { Success = false, Message = "date VEYA year+month gönderilmeli" });
                }

                // TR (UTC+3) -> UTC: 3 saat geri
                var startUtc = startTr.AddHours(-3);
                var endUtc = endTr.AddHours(-3);

                var sessions = await _parkingSessionService.GetSessionsByDateRangeAsync(autoParkId, startUtc, endUtc);
                return Ok(new { Success = true, Data = MaskUserPaymentIds(sessions) });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}