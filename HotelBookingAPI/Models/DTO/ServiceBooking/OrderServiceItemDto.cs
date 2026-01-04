using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.DTO.ServiceBooking
{
    public class OrderServiceItemDto
    {
        public Guid Id { get; set; }
        public Guid ServiceOrderId { get; set; }
        public Guid ServiceId { get; set; }
        public decimal UnitPrice { get; set; }

        public bool? IsApproved { get; set; }
        public ServiceDto? Service { get; set; }
    }
}
