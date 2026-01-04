

namespace HotelBookingDesktop.Models.DTO
{
    public class ImageDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Guid? RoomId { get; set; }
        public Guid? ServiceId { get; set; }
    }
}
