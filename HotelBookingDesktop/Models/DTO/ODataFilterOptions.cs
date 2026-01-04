namespace HotelBookingDesktop.Models.DTO
{
    public class ODataFilterOptions
    {
        public string? RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public Guid? RoomTypeId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public double? MinRating { get; set; }
        public bool? IsAvailable { get; set; }
        public bool WithRatingOnly { get; set; }
        public int? MinCapacity { get; set; }
        public int? MaxCapacity { get; set; }
        public string? Description { get; set; }
    }
}