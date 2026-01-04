namespace HotelBookingAPI.Models.DTO
{
	public class UpdatePasswordDTO
	{
		public Guid UserId { get; set; }
		public string OldPassword { get; set; }
		public string NewPassword { get; set; }
		public string ConfirmPassword { get; set; }
	}
}
