namespace HotelBookingDesktop.Models.DTO
{
    public class UpdateImageDto
    {
        public string ImageUrl { get; set; } = string.Empty;
        public Guid? RoomId { get; set; }
        public Guid? ServiceId { get; set; }
    }
}
