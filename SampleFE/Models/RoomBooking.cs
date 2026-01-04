using System.ComponentModel.DataAnnotations.Schema;

namespace SampleFE.Models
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
        public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;

        // Navigation properties
        public virtual User? User { get; set; } = null!;
        public virtual Room? Room { get; set; } = null!;
    }
}
