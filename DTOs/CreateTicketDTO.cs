namespace TicketsManagement.DTOs
{
    public class CreateTicketDTO
    {
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Priority { get; set; } = null!;
    }
}
