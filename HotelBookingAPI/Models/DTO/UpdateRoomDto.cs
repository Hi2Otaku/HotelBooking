using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.Models.DTO
{
    public class UpdateRoomDto
    {
        public string? RoomId { get; set; }

        public string? RoomNumber { get; set; }

        public int? Capacity { get; set; }

        public decimal? PricePerNight { get; set; }

        public string? Description { get; set; }

        public bool? IsAvailable { get; set; }

        public Guid? RoomTypeId { get; set; }
    }
}
