using System.ComponentModel.DataAnnotations;

namespace HotelBookingDesktop.Models.DTO
{
    public class UpdateRoomDto
    {
        public string RoomId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public Guid RoomTypeId { get; set; }
    }
}