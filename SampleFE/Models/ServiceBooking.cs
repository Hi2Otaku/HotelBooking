using System.ComponentModel.DataAnnotations.Schema;

namespace SampleFE.Models
{
    public class ServiceBooking : BaseAuditableEntity
    {
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(Service))]
        public Guid ServiceId { get; set; }
        [ForeignKey(nameof(Room))]
        public Guid RoomId { get; set; }
        [ForeignKey(nameof(AssignedStaff))]
        public Guid? AssignedStaffId { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalPrice { get; set; }
        public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;

        // Navigation properties
        public virtual User? User { get; set; } = null!;
        public virtual Service? Service { get; set; } = null!;
        public virtual Room? Room { get; set; } = null!;
        public virtual User? AssignedStaff { get; set; } = null!;
    }
}
