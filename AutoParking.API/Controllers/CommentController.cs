using Microsoft.AspNetCore.Mvc;
using AutoParking.Core.Entities;
using AutoParking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;


namespace AutoParking.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;

        }



        [HttpGet("{id}/getallcomments")]
        public async Task<ActionResult<List<AutoParkComment>>> GetAllComments(string autoParkId)
        {
            try
            {
                var comments = await _commentService.GetAllCommentsAsync(autoParkId);
                return Ok(comments);
            }
            catch (Exception ex)
            {
                return BadRequest($"Yorumlar alınamadı: {ex.Message}");
            }
        }

        
        [HttpPost("{id}/createcomment")]
        public async Task<ActionResult<string>> CreateComment(string id, [FromBody] AutoParkComment comment)
        {
            try
            {
                var commentId = await _commentService.CreateCommentAsync(id, comment);
                return CreatedAtAction(nameof(CreateComment), new { id = commentId }, commentId);
            }
            catch (Exception ex)
            {
                return BadRequest($"Yorum eklenemedi: {ex.Message}");
            }
        }


    }

}