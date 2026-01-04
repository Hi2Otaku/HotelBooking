namespace HotelBookingDesktop.Models.DTO
{
    public class RoomDto
    {
        public Guid Id { get; set; }
        public string RoomId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public Guid RoomTypeId { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }

        public double Rating
        {
            get => AverageRating;
            set => AverageRating = value;
        }
        public int ImageCount { get; set; }

        public string RatingDisplay => AverageRating > 0 ? $"{AverageRating:F1} ({TotalReviews})" : "No Rating";
    }
}