using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.Models.DTO
{
    public class UpdateReviewDto
    {
        [Required(ErrorMessage = "Review ID is required.")]
        public Guid ReviewId { get; set; }
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Content must be between 10 and 1000 characters.")]
        public string? Content { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public double? Rating { get; set; }
    }

}
