// File: Views/AddEditBookingWindow.xaml.cs
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingDesktop.Interfaces;
using HotelBookingDesktop.Services;
using System.Text;
using System.Windows;

namespace HotelBookingDesktop.Views
{
	public partial class AddEditBookingWindow : Window
	{
		private readonly BookingService _bookingService; // <-- THAY ĐỔI
		private readonly RoomBookingDto _currentBooking;
		private readonly bool _isEditMode;

		// Constructor cho Thêm mới
		public AddEditBookingWindow(BookingService bookingService) // <-- THAY ĐỔI
		{
			InitializeComponent();
			_bookingService = bookingService; // <-- THAY ĐỔI
			_isEditMode = false;
			_currentBooking = new RoomBookingDto();
		}

		// Constructor cho Sửa
		public AddEditBookingWindow(BookingService bookingService, RoomBookingDto bookingToEdit) // <-- THAY ĐỔI
		{
			InitializeComponent();
			_bookingService = bookingService; // <-- THAY ĐỔI
			_currentBooking = bookingToEdit;
			_isEditMode = true;
			PopulateData();
		}

		private void PopulateData()
		{
			RoomIdTextBox.Text = _currentBooking.RoomId.ToString();
			UserIdTextBox.Text = _currentBooking.UserId.ToString();
			CheckInDatePicker.SelectedDate = _currentBooking.CheckInDate;
			CheckOutDatePicker.SelectedDate = _currentBooking.CheckOutDate;
			TotalPriceTextBox.Text = _currentBooking.TotalPrice.ToString();
			StatusComboBox.SelectedItem = _currentBooking.BookingStatus;
		}

		private async void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			var errors = new StringBuilder();

			// 1. Kiểm tra Room ID
			if (!Guid.TryParse(RoomIdTextBox.Text, out Guid roomId))
			{
				errors.AppendLine("- Room ID không hợp lệ.");
			}

			// 2. Kiểm tra User ID
			if (!Guid.TryParse(UserIdTextBox.Text, out Guid userId))
			{
				errors.AppendLine("- User ID không hợp lệ.");
			}

			// 3. Kiểm tra ngày
			if (CheckInDatePicker.SelectedDate == null)
			{
				errors.AppendLine("- Vui lòng chọn ngày Check-In.");
			}
			if (CheckOutDatePicker.SelectedDate == null)
			{
				errors.AppendLine("- Vui lòng chọn ngày Check-Out.");
			}
			if (CheckInDatePicker.SelectedDate != null && CheckOutDatePicker.SelectedDate != null &&
				CheckOutDatePicker.SelectedDate.Value.Date < CheckInDatePicker.SelectedDate.Value.Date)
			{
				errors.AppendLine("- Ngày Check-Out không thể sớm hơn ngày Check-In.");
			}

			// 4. Kiểm tra Total Price
			if (!decimal.TryParse(TotalPriceTextBox.Text, out decimal totalPrice) || totalPrice < 0)
			{
				errors.AppendLine("- Total Price phải là một số không âm.");
			}

			// 5. Kiểm tra Booking Status
			if (StatusComboBox.SelectedItem == null)
			{
				errors.AppendLine("- Vui lòng chọn trạng thái Booking.");
			}

			// Nếu có lỗi, hiển thị thông báo và dừng lại
			if (errors.Length > 0)
			{
				MessageBox.Show("Vui lòng sửa các lỗi sau:\n\n" + errors.ToString(), "Dữ liệu không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			_currentBooking.RoomId = Guid.Parse(RoomIdTextBox.Text);
			_currentBooking.UserId = Guid.Parse(UserIdTextBox.Text);
			_currentBooking.CheckInDate = CheckInDatePicker.SelectedDate.Value;
			_currentBooking.CheckOutDate = CheckOutDatePicker.SelectedDate.Value;
			_currentBooking.TotalPrice = decimal.Parse(TotalPriceTextBox.Text);
			_currentBooking.BookingStatus = (HotelBookingAPI.Models.Enums.RoomBookingStatus)StatusComboBox.SelectedItem;

			try
			{
				// Sử dụng các giá trị đã được parse và kiểm tra thành công
				_currentBooking.RoomId = roomId;
				_currentBooking.UserId = userId;
				_currentBooking.CheckInDate = CheckInDatePicker.SelectedDate.Value;
				_currentBooking.CheckOutDate = CheckOutDatePicker.SelectedDate.Value;
				_currentBooking.TotalPrice = totalPrice;
				_currentBooking.BookingStatus = (HotelBookingAPI.Models.Enums.RoomBookingStatus)StatusComboBox.SelectedItem;

				if (_isEditMode)
				{
					UpdateRoomBookingDto updateRoomBookingDto = new UpdateRoomBookingDto();
					updateRoomBookingDto.bookingId = _currentBooking.Id;
					updateRoomBookingDto.CheckInDate = _currentBooking.CheckInDate;
					updateRoomBookingDto.CheckOutDate = _currentBooking.CheckOutDate;
					updateRoomBookingDto.BookingStatus = _currentBooking.BookingStatus;

					await _bookingService.UpdateBookingAsync(_currentBooking.Id, updateRoomBookingDto);
				}
				else
				{
					await _bookingService.CreateBookingAsync(_currentBooking);
				}
				DialogResult = true; // Báo hiệu thành công
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lưu booking thất bại: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}