using HotelBookingAPI.Models.Enums;

namespace HotelBookingAPI.Models.DTO.RoomBooking
{
    public class RoomBookingDto
    {
        public Guid Id { get; set; }
        public Guid RoomId { get; set; }
        public Guid UserId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public RoomBookingStatus BookingStatus { get; set; } = RoomBookingStatus.Pending;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
