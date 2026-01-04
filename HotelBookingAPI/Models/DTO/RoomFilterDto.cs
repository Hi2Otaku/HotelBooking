namespace HotelBookingAPI.Models.DTO
{
    public class RoomFilterDto
    {
        public bool? IsAvailable { get; set; }
        public Guid? RoomTypeId { get; set; }
        public int? MinCapacity { get; set; }
        public int? MaxCapacity { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? RoomNumber { get; set; }
        public string? SearchTerm { get; set; }
    }
}
