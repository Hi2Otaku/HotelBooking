using HotelBookingAPI.Models.BaseEntities;
using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations.Schema;
namespace HotelBookingAPI.Models.Entities
{
    public class Image : BaseAuditableEntity
    {
        public string ImageUrl { get; set; } = string.Empty;
        [ForeignKey(nameof(Room))]
        public Guid? RoomId { get; set; }
        public virtual Room? Room { get; set; } = null!;
        
        [ForeignKey(nameof(Service))]
        public Guid? ServiceId { get; set; }
        public virtual Service? Service { get; set; } = null!;
    }
    
}
