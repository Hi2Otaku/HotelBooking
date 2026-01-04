namespace HotelBookingAPI.Models.DTO
{
    public class ReviewResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid RoomId { get; set; }
        public string Content { get; set; } = string.Empty;
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? UserName { get; set; }
        public string? UserEmail { get; set; }

    }
}
