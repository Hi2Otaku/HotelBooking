using System.ComponentModel.DataAnnotations;
using HotelBookingAPI.Models.Entities;

namespace HotelBookingAPI.Models.DTO
{
    public class UserProfileDto
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(50)]
        [MinLength(5)]
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public bool? EmailConfirmed { get; set; }
        public string? PhoneNumber { get; set; }

        [MinLength(0)]
        public string? Bio { get; set; }
        public int? Points { get; set; }
        public bool? PhoneNumberConfirmed { get; set; }
        public bool? TwoFactorEnabled { get; set; }
        public IList<string>? Roles { get; set; }

        public List<Notification>? Notifications { get; set; } = [];
    }
}
