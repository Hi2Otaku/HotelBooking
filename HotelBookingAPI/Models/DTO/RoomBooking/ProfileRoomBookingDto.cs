using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Enums;

namespace HotelBookingAPI.Models.DTO.RoomBooking
{
    public class ProfileRoomBookingDto
    {
        public Guid Id { get; set; }

        public Guid RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public RoomBookingStatus BookingStatus { get; set; } = RoomBookingStatus.Pending;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual List<ServiceDto> Services { get; set; } = new List<ServiceDto>();
    }
}
