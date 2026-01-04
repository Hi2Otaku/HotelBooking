namespace HotelBookingAPI.Models.DTO
{
    public class RoomLiteDto
    {
        public Guid Id { get; set; }
        public string RoomId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}
