using HotelBookingAPI.Models.BaseEntities;
using HotelBookingAPI.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.Entities
{
    public class RoomBooking : BaseAuditableEntity
    {
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(Room))]
        public Guid RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public RoomBookingStatus BookingStatus { get; set; } = RoomBookingStatus.Pending;

        // Navigation properties
        public virtual User? User { get; set; } = null!;
        public virtual Room? Room { get; set; } = null!;
    }
}
