namespace HotelBookingAPI.Models.DTO
{
    public class UpdateImageDto
    {
        public string? ImageUrl { get; set; } = null;
        public Guid? RoomId { get; set; } = null;
        public Guid? ServiceId { get; set; } = null;

        // Additional properties can be added here if needed
        // For example, you might want to include a property for the image's alt text or description
    }
}
