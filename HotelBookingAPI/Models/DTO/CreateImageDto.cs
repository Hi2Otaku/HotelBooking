using HotelBookingAPI.Models.Entities;

namespace HotelBookingAPI.Models.DTO
{
    public class CreateImageDto
    {
        public string ImageUrl { get; set; } = string.Empty;
        public Guid? RoomId { get; set; }        
        public Guid? ServiceId { get; set; }        
    }
}
