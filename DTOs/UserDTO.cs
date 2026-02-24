using System.Text.Json.Serialization;
using TicketsManagement.Models;

namespace TicketsManagement.DTOs
{
    public class UserDTO
    {

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string RoleName { get; set; } = null!;
        [JsonIgnore]

        public virtual Role? Role { get; set; }
    }
}
