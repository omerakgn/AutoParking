using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Core.Interfaces;

namespace AutoParking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FirebaseTestController : ControllerBase
    {
        private readonly IFirebaseService _firebaseService;
        private const string CollectionName = "businessregistration";

        public FirebaseTestController(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] User user)
        {
            try
            {
                user.CreatedAt = DateTime.UtcNow;
                var docId = await _firebaseService.AddDocument(CollectionName,user);
                return Ok(new { UserId = docId, Message = "User created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUser(string userId)
        {
            try
            {
                var user = await _firebaseService.GetDocument<User>(CollectionName, userId);
                if (user == null)
                    return NotFound("User not found");
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser(string userId, [FromBody] User user)
        {
            try
            {
                var existingUser = await _firebaseService.GetDocument<User>(CollectionName, userId);
                if (existingUser == null)
                    return NotFound("User not found");

                user.Id = userId; // Ensure the ID is set correctly
                await _firebaseService.UpdateDocument(CollectionName, userId, user);
                return Ok(new { Message = "User updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            try
            {
                var existingUser = await _firebaseService.GetDocument<User>(CollectionName, userId);
                if (existingUser == null)
                    return NotFound("User not found");

                await _firebaseService.DeleteDocument(CollectionName, userId);
                return Ok(new { Message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _firebaseService.GetAllDocuments<User>(CollectionName);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
} 