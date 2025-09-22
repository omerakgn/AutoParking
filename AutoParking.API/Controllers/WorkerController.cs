using AutoParking.Application.Interfaces;
using AutoParking.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using AutoParking.Application.DTOs;
using AutoMapper;

namespace AutoParking.API.Controllers
{
    [ApiController]
    [Route("api/v1/worker/")]
    public class WorkersController : ControllerBase
    {
        private readonly IWorkerService _workerService;
        private readonly IParkingSpotService _parkingSpotService;
        private readonly IAuthenticatedUserService _authUserService;
        private readonly IMapper _mapper;

        public WorkersController(IWorkerService workerService, IMapper mapper, IParkingSpotService parkingSpotService, IAuthenticatedUserService authUserService)
        {
            _workerService = workerService;
            _mapper = mapper;
            _parkingSpotService = parkingSpotService;
            _authUserService = authUserService;
        }

        [HttpPost("update-parkinglot/{spotid}")]
        public async Task<IActionResult> UpdateParkingLot(string spotId, [FromBody] ParkingSpotEditByWorker parkingspot, [FromHeader] string Authorization)
        {
            if (string.IsNullOrEmpty(Authorization))
                return Unauthorized(new { Success = false, Message = "Authorization header gerekli" });

            string token = Authorization.Replace("Bearer ", "");
            var uid = await _authUserService.GetUidFromToken(token);

            //var worker = _workerService.



            
        }
        

    }
}
