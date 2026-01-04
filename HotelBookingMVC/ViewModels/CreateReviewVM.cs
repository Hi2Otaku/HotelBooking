using System.ComponentModel.DataAnnotations;

namespace HotelBookingMVC.ViewModels
{
    public class CreateReviewVM
    {
        [Required]
        public Guid RoomId { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 3, ErrorMessage = "Content must be between 3 and 1000 characters.")]
        public string Content { get; set; } = string.Empty;

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public double Rating { get; set; }
        public Guid UserId { get; set; }
    }
}
