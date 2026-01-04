using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingAPI.Models.Entities;
using HotelBookingDesktop.Models.DTO;
using HotelBookingDesktop.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HotelBookingDesktop.Views.PartialViews
{
	public partial class BookingPage : UserControl
	{
		// Sử dụng lớp service cụ thể, không phải interface
		private readonly BookingService _bookingService;

		// Constructor nhận lớp BookingService cụ thể
		public BookingPage(BookingService bookingService)
		{
			InitializeComponent();

			// Sửa lỗi: Gán cho biến của lớp (_bookingService)
			_bookingService = bookingService;

			Loaded += BookingPage_Loaded;
		}

		private async void BookingPage_Loaded(object sender, RoutedEventArgs e)
		{
			await LoadBookingsAsync();
		}

		private async Task LoadBookingsAsync()
		{
			try
			{
				// Gọi phương thức từ _bookingService
				var bookings = await _bookingService.GetAllBookingsAsync();

				var displayBooking = new List<DisplayRoomBookingDto>();
				foreach (var booking in bookings)
				{
					var temp = new DisplayRoomBookingDto
					{
						Id = booking.Id,
						CheckInDate = booking.CheckInDate,
						CheckOutDate = booking.CheckOutDate,
						TotalPrice = booking.TotalPrice,
						UserName = booking.User?.UserName ?? "Không có tên người dùng",
						RoomNumber = booking.Room?.RoomNumber ?? "Không có số phòng",
						BookingStatus = booking.BookingStatus,
					};

					displayBooking.Add(temp);
					
				}

				BookingsGrid.ItemsSource = bookings;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Không thể tải danh sách booking: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private async void AddBookingButton_Click(object sender, RoutedEventArgs e)
		{
			// Khi mở cửa sổ mới, chúng ta vẫn lấy service từ DI container để đảm bảo tính nhất quán
			var addEditWindow = App.Services.GetRequiredService<AddEditBookingWindow>();
			addEditWindow.Owner = Window.GetWindow(this);

			if (addEditWindow.ShowDialog() == true)
			{
				await LoadBookingsAsync();
			}
		}

		private async void EditButton_Click(object sender, RoutedEventArgs e)
		{
			if (BookingsGrid.SelectedItem is RoomBooking selectedBooking)
			{
				// Lấy BookingService từ DI container và truyền vào cửa sổ chỉnh sửa
				var bookingService = App.Services.GetRequiredService<BookingService>();

				RoomBookingDto dto = new RoomBookingDto();
				dto.Id = selectedBooking.Id;
				dto.RoomId = selectedBooking.RoomId;
				dto.UserId = selectedBooking.UserId;
				dto.CheckInDate = selectedBooking.CheckInDate;
				dto.CheckOutDate = selectedBooking.CheckOutDate;
				dto.TotalPrice = selectedBooking.TotalPrice;
				dto.BookingStatus = selectedBooking.BookingStatus;

				var addEditWindow = new AddEditBookingWindow(bookingService, dto);
				addEditWindow.Owner = Window.GetWindow(this);

				if (addEditWindow.ShowDialog() == true)
				{
					await LoadBookingsAsync();
				}
			}
		}
	}
}
