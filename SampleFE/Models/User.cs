

namespace SampleFE.Models
{
    public class User : BaseUser
    {
        public DateTime? LastActive {get; set;}

        public virtual ICollection<Notification>? Notifications { get; set; } = [];
    }
}
