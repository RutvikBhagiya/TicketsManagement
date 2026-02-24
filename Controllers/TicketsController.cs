using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsManagement.DTOs;
using TicketsManagement.Models;
using TicketsManagement.Services;

namespace TicketsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        public readonly TicketManagementContext _context;

        public TicketsController(TicketManagementContext context)
        {
            _context = context;
        }

        [Authorize(Roles =("MANAGER,SUPPORT,USER"))]
        [HttpGet]

        public async Task<IActionResult> GetTickets()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var userId))
            {
                return Unauthorized();
            }

            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

            if(role == "MANAGER")
            {
                var tickets = await _context.Tickets
                    .Select(u => new
                    {
                        id =u.Id,
                        title = u.Title,
                        description =u.Description,
                        status = u.Status,
                        priority =u.Priority,
                        created_by= new
                        {
                            id =u.CreatedByNavigation.Id,
                            name= u.CreatedByNavigation.Name,
                            email = u.CreatedByNavigation.Email,
                            role = new
                            {
                                id =u.CreatedByNavigation.Role.Id,
                                Name= u.CreatedByNavigation.Role.Name
                            },
                            created_at = u.CreatedByNavigation.CreatedAt
                        },
                        assigned_to = new
                        {
                            id= u.AssignedToNavigation.Id,
                            name = u.AssignedToNavigation.Name,
                            email =u.AssignedToNavigation.Email,
                            role = new
                            {
                                id = u.CreatedByNavigation.Role.Id,
                                Name = u.CreatedByNavigation.Role.Name
                            },
                            created_at =u.AssignedToNavigation.CreatedAt
                        },
                        created_at =u.CreatedAt
                    })
                    .ToListAsync();
                return Ok(tickets);

            }
            else if(role == "USER")
            {
                var tickets = await _context.Tickets.Where(t=>t.CreatedBy == userId).ToListAsync();
                return Ok(tickets);
            }
            else
            {
                var tickets = await _context.Tickets.Where(t => t.AssignedTo == userId).ToListAsync();
                return Ok(tickets);
            }

        }


        [Authorize(Roles =("MANAGER,USER"))]
        [HttpPost]

        public async Task<IActionResult> CreateTicket(CreateTicketDTO ticket)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var userId))
            {
                return Unauthorized();
            }

            var newTicket = new Ticket
            {
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                Status = "OPEN",
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Tickets.AddAsync(newTicket);
            await _context.SaveChangesAsync();

            return Ok(newTicket);
        }

        [Authorize(Roles =("MANAGER,SUPPORT"))]
        [HttpPatch("{id}/assign")]

        public async Task<IActionResult> AssignTicket(int id, AssignDTO dto)
        {
            var existTicket = _context.Tickets.Find(id);

            if (existTicket == null) 
            {
                return BadRequest("Ticket Not Found");
            }

            existTicket.AssignedTo = dto.UserId;

            await _context.SaveChangesAsync();
            return Ok(existTicket);
        }

        [Authorize(Roles = ("MANAGER,SUPPORT"))]
        [HttpPatch("{id}/status")]

        public async Task<IActionResult> UpdateStatusTicket(int id, StatusDTO dto)
        {
            var existTicket = _context.Tickets.Find(id);

            if (existTicket == null)
            {
                return BadRequest("Ticket Not Found");
            }

            existTicket.Status = dto.Status;

            await _context.SaveChangesAsync();
            return Ok(existTicket);
        }

        [Authorize(Roles = "MANAGER")]
        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteTicket(int id)
        {
            var exist = await _context.Tickets.FindAsync(id);

            if(exist == null)
            {
                return NotFound("Ticket not found");
            }

            _context.Tickets.Remove(exist);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}