using HotelBookingAPI.Models.Enums;

namespace HotelBookingAPI.Models.DTO
{
	public class UpdateRoomBookingDto
	{
		public Guid bookingId { get; set; }
		public DateTime CheckInDate { get; set; }
		public DateTime CheckOutDate { get; set; }		
		public RoomBookingStatus BookingStatus { get; set; }
	}
}
