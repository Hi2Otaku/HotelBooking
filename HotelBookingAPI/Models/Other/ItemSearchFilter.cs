namespace HotelBookingAPI.Models.Other
{
    public class ItemSearchFilter
    {
        public string? Keyword { get; set; }
        public string? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? FromPrice { get; set; }
        public decimal? ToPrice { get; set; }
    }
}
