using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;

namespace HotelBookingAPI.Models.DTO.StaffDto
{
    public class StaffOrderServiceItemDto
    {
        public Guid Id { get; set; }
        public Guid ServiceOrderId { get; set; }
        public Guid ServiceId { get; set; }
        public decimal UnitPrice { get; set; }
        public bool? IsApproved { get; set; }
        public virtual StaffOrderServiceDto? ServiceOrder { get; set; }
        public ServiceDto? Service { get; set; }        
    }
}
