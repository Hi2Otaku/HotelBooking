namespace HotelBookingAPI.Models.DTO
{
    public class RoomRatingStatsDto
    {
        public Guid RoomId { get; set; }
        public double AverageRating { get; set; }
        public double TotalReviews { get; set; }
        public Dictionary<double, double> RatingDistribution { get; set; } = new();
    }
}
