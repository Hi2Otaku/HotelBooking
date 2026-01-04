namespace HotelBookingAPI.Models.DTO.User
{
    public class UserDto
    {
        public Guid Id { get; set; }

        public string? UserName { get; set; }
        public string? Email { get; set; }
        public DateTime? LastActive { get; set; }
        public List<string> Roles { get; set; }

    }
}
