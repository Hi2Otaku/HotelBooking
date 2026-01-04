using HotelBookingAPI.Models.BaseEntities;
using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.Entities
{
    public class Notification : BaseAuditableEntity
    {
        public string Content { get; set; }
        public virtual User? User { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(RoomBooking))]
        public Guid? RoomBookingId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
