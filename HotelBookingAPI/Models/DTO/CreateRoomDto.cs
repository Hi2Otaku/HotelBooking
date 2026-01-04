using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.Models.DTO
{
    public class CreateRoomDto
    {
        [Required]
        public string RoomId { get; set; } = string.Empty;

        [Required]
        public string RoomNumber { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public decimal PricePerNight { get; set; }

        public string Description { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        [Required]
        public Guid RoomTypeId { get; set; }
    }
}
