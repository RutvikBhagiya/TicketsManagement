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
    public class AuthController : ControllerBase
    {
        public readonly TicketManagementContext _context;
        public readonly TokenService _tokenService; 
        public AuthController(TicketManagementContext context, TokenService service)
        { 
            _context = context;
            _tokenService = service;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDTO dto)
        {
            var user = _context.Users.Include(u=> u.Role).FirstOrDefault(u => u.Email == dto.Email && u.Password == dto.Password);

            if(user == null)
            {
                return BadRequest("Invalid email or password");
            }

            var token = _tokenService.CreateToken(user);
            return Ok(token);

        }
    }
}
