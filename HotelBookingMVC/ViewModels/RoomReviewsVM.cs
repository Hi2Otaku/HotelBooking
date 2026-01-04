namespace HotelBookingMVC.ViewModels
{
    public class RoomReviewsVM
    {
        public Guid RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public List<ReviewDisplayVM> Reviews { get; set; } = new();
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public bool CanAddReview { get; set; }
    }
}
