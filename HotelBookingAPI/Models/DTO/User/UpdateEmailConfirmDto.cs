namespace HotelBookingAPI.Models.DTO.User
{
    public class UpdateEmailConfirmDto
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }        
        public bool EmailConfirmed { get; set; } = false; // Default to true for email confirmation
    }
}
