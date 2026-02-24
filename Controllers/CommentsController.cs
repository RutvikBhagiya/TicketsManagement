using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketsManagement.DTOs;
using TicketsManagement.Models;

namespace TicketsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        public readonly TicketManagementContext _context;

        public CommentsController(TicketManagementContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpPost("{id}/comments")]

        public async Task<IActionResult> PostComment(int id, CommentDTO dto)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var userId))
            {
                return Unauthorized();
            }
            var ticketExist = await _context.Tickets.FindAsync(id);

            if (ticketExist == null)
            {
                return NotFound("Ticket not exist");
            }

            var comment = new TicketComment
            {
                TicketId = id,
                UserId = userId,
                Comment = dto.Comment,
                CreatedAt = DateTime.Now,
            };

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(comment);
        }

        [Authorize]
        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetCommentsOfTicket(int id)
        {
            var ticketExist = await _context.Tickets.FindAsync(id);

            if (ticketExist == null)
            {
                return NotFound("Ticket not exist");
            }

            return Ok(ticketExist);
        }

        [Authorize]
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchComment(int id, CommentDTO dto)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var userId))
            {
                return Unauthorized();
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

            var existComment = await _context.TicketComments.FindAsync(id);
            if (existComment == null)
            {
                return NotFound("Comment not found");
            }

            if(role == "MANAGER")
            {
                existComment.Comment = dto.Comment;
                await _context.SaveChangesAsync();

                return Ok(existComment);
            }
            else
            {
                if (existComment.User.Id == userId)
                {
                    existComment.Comment = dto.Comment;
                    await _context.SaveChangesAsync();

                    return Ok(existComment);
                }
                else
                {
                    return Forbid("Its not your comment");
                }
            }
            
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var userId))
            {
                return Unauthorized();
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

            var existComment = await _context.TicketComments.FindAsync(id);
            if (existComment == null)
            {
                return NotFound("Comment not found");
            }

            if (role == "MANAGER")
            {
                _context.TicketComments.Remove(existComment);
                await _context.SaveChangesAsync();

                return Ok(existComment);
            }
            else
            {
                if (existComment.User.Id == userId)
                {
                    _context.TicketComments.Remove(existComment);
                    await _context.SaveChangesAsync();

                    return Ok(existComment);
                }
                else
                {
                    return Forbid("Its not your comment");
                }
            }

        }
    }
}
