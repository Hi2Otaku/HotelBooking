
using System.ComponentModel.DataAnnotations.Schema;

namespace SampleFE.Models
{
    public class Room : BaseAuditableEntity
    {
        public string RoomId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        [ForeignKey(nameof(RoomType))]
        public Guid RoomTypeId { get; set; }

        // Navigation properties
        public virtual RoomType? RoomType { get; set; } = null!;
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    }
}
