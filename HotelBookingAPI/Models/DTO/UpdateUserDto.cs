namespace HotelBookingAPI.Models.DTO
{
    public class UpdateUserDto
    {
        public Guid Id { get; set; }
        public string? Bio { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
