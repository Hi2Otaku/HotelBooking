using HotelBookingAPI.Models.BaseEntities;
using HotelBookingAPI.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.Entities
{
    public class ServiceOrder : BaseAuditableEntity
    {
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(RoomBooking))]
        public Guid RoomBookingId { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
        public ServiceBookingStatus BookingStatus { get; set; } = ServiceBookingStatus.Pending;

        // Navigation
        public virtual User? User { get; set; }
        public virtual RoomBooking? RoomBooking { get; set; }
        public virtual ICollection<ServiceOrderItem> Items { get; set; } = new List<ServiceOrderItem>();
    }
}
