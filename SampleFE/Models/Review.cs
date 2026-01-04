
using System.ComponentModel.DataAnnotations.Schema;

namespace SampleFE.Models
{
    public class Review : BaseAuditableEntity
    {
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(Room))]  
        public Guid RoomId { get; set; }
        public string Content { get; set; } = string.Empty;
        public double Rating { get; set; }

        // Navigation properties
        public virtual User? User { get; set; } = null!;
        public virtual Room? Room { get; set; } = null!;
    }
}
