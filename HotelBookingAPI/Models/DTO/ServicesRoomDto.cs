namespace HotelBookingAPI.Models.DTO
{
	public class ServicesRoomDto
	{
		public Guid RoomId { get; set; }
		public List<Guid> SelectedServiceIds { get; set; } = new List<Guid>();
	}
}
