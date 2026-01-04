using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Models.Enums;
using HotelBookingAPI.Models.DTO.User;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.DTO.ServiceBooking
{
    public class OrderServiceDto
    {
        public DateTime BookingDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
        public ServiceBookingStatus BookingStatus { get; set; } = ServiceBookingStatus.Pending;

        public UserDto? User { get; set; }
        public RoomOrderDto? Room { get; set; }
        public ICollection<OrderServiceItemDto> Items { get; set; } = new List<OrderServiceItemDto>();
    }
}
