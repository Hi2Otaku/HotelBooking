using HotelBookingAPI.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Models.DTO
{
	public class DisplayRoomBookingDto
	{
		public Guid Id { get; set; }
		public string RoomNumber { get; set; }
		public string UserName { get; set; }
		public DateTime CheckInDate { get; set; }
		public DateTime CheckOutDate { get; set; }
		public decimal TotalPrice { get; set; }
		public RoomBookingStatus BookingStatus { get; set; } = RoomBookingStatus.Pending;
	}
}
