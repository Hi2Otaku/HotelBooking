namespace HotelBookingAPI.Models.DTO.Service
{
    public class ServiceDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string ImageUrl { get; set; } = "https://earlsmere.co.uk/cdn/shop/products/STG-00127-SWL-Grouped-01.png?v=1644241639";

        public List<RoomServiceDetailDto> Rooms { get; set; } = new List<RoomServiceDetailDto>();
    }
}
