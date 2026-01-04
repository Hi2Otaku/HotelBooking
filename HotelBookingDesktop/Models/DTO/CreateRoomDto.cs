using System.ComponentModel.DataAnnotations;

namespace HotelBookingDesktop.Models.DTO
{
    public class CreateRoomDto
    {
        public string RoomId { get; set; } = string.Empty; 
        public string RoomNumber { get; set; } = string.Empty; 
        public int Capacity { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; } = true;
        public Guid RoomTypeId { get; set; }
    }
}