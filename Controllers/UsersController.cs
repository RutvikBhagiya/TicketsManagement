using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Data;
using TicketsManagement.DTOs;
using TicketsManagement.Models;

namespace TicketsManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        public readonly TicketManagementContext _context;

        public UsersController(TicketManagementContext context)
        {
            _context = context;
        }

        [Authorize(Roles ="MANAGER")]
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    id =u.Id,
                    name = u.Name,
                    email =u.Email,
                    role = new
                    {
                        id =u.Role.Id,
                        name =u.Role.Name
                    },
                    created_at = u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }


        [Authorize(Roles ="MANAGER")]
        [HttpPost]
        public async Task<IActionResult> CreateUser(UserDTO user)
        {

            if (user == null)
            {
                return BadRequest("User not provided");
            }

            var roleId = await _context.Roles.Where(r => user.RoleName == r.Name).Select(r => (int?)r.Id).FirstOrDefaultAsync();

            if (roleId == null)
            {
                return BadRequest("Role not found");
            }

            var newUser = new User
            {
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                RoleId = roleId.Value,
                CreatedAt = DateTime.Now
            };

            var res = new
            {
                id = newUser.Id,
                name = newUser.Name,
                email = newUser.Email,
                role = new
                {
                    id = roleId,
                    name = user.RoleName
                },
                created_at = newUser.CreatedAt
            };

            await _context.Users.AddAsync(newUser);

            return Ok(res);
        }
    }
}
