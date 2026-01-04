namespace HotelBookingAPI.Models.DTO.Service
{
    public class ServiceStatusDto
    {
        public Guid serviceId { get; set; }
        public bool status { get; set; } = false;
    }
}
