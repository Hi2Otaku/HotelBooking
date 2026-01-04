using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingAPI.Models.DTO.User;
using HotelBookingAPI.Models.Enums;


namespace HotelBookingAPI.Models.DTO.StaffDto
{
    public class StaffOrderServiceDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public Guid RoomBookingId { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
        public ServiceBookingStatus BookingStatus { get; set; } = ServiceBookingStatus.Pending;
        // Navigation
        public virtual UserDto? User { get; set; }
        public virtual RoomBookingDto? RoomBooking { get; set; }
        public virtual ICollection<StaffOrderServiceItemDto> Items { get; set; } = new List<StaffOrderServiceItemDto>();
    }
}
