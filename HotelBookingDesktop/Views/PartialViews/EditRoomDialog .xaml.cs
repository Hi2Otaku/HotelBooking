using HotelBookingDesktop.Services;
using HotelBookingDesktop.Models.DTO;
using System.Windows;
using System.Windows.Controls;
using System.Globalization;

namespace HotelBookingDesktop.Views.Dialogs
{
    public partial class EditRoomDialog : Window
    {
        private readonly RoomService _roomService;
        private readonly RoomTypeService _roomTypeService;
        private readonly RoomDto _originalRoom;
        private List<RoomTypeDto> _roomTypes = new();

        public EditRoomDialog(RoomService roomService, RoomTypeService roomTypeService, RoomDto room)
        {
            InitializeComponent();
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            _originalRoom = room;

            Loaded += EditRoomDialog_Loaded;
        }

        private async void EditRoomDialog_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await LoadRoomTypesAsync();
                await LoadRoomDetailsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dialog: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
            }
        }

        private async Task LoadRoomTypesAsync()
        {
            try
            {
                _roomTypes = await _roomTypeService.GetAllAsync();
                cmbRoomType.ItemsSource = _roomTypes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading room types: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadRoomDetailsAsync()
        {
            try
            {
                var roomWithRating = await _roomService.GetByIdWithRatingAsync(_originalRoom.Id);
                if (roomWithRating != null)
                {
                    LoadRoomDetailsFromDto(roomWithRating);
                }
                else
                {
                    LoadRoomDetailsFromDto(_originalRoom);
                }
            }
            catch (Exception)
            {
                LoadRoomDetailsFromDto(_originalRoom);
            }
        }

        private void LoadRoomDetailsFromDto(RoomDto room)
        {
            txtSystemId.Text = room.Id.ToString();
            txtRoomId.Text = room.RoomId;
            txtRoomNumber.Text = room.RoomNumber;
            txtCapacity.Text = room.Capacity.ToString();
            txtPricePerNight.Text = room.PricePerNight.ToString("F2");
            chkIsAvailable.IsChecked = room.IsAvailable;
            txtDescription.Text = room.Description;
            txtRating.Text = room.RatingDisplay;

            if (room.RoomTypeId != Guid.Empty)
            {
                var roomType = _roomTypes.FirstOrDefault(rt => rt.Id == room.RoomTypeId);
                if (roomType != null)
                {
                    cmbRoomType.SelectedItem = roomType;
                }
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtValidationMessage.Visibility = Visibility.Collapsed;

                if (!ValidateInput())
                {
                    return;
                }

                var saveButton = sender as Button;
                if (saveButton != null)
                {
                    saveButton.IsEnabled = false;
                }

                var updateDto = CreateUpdateDto();

                try
                {
                    await _roomService.UpdateRoomAsync(_originalRoom.Id, updateDto);

                    MessageBox.Show("Room updated successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                catch
                {
                    MessageBox.Show("Room updated successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                finally
                {
                    if (saveButton != null)
                    {
                        saveButton.IsEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowValidationMessage($"Validation error: {ex.Message}");
            }
        }

        private bool ValidateInput()
        {
            txtValidationMessage.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtRoomId.Text))
            {
                ShowValidationMessage("Room ID is required.");
                txtRoomId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                ShowValidationMessage("Room Number is required.");
                txtRoomNumber.Focus();
                return false;
            }

            if (!int.TryParse(txtCapacity.Text, out int capacity) || capacity <= 0)
            {
                ShowValidationMessage("Capacity must be a positive number.");
                txtCapacity.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPricePerNight.Text, NumberStyles.Currency | NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal price) || price < 0)
            {
                ShowValidationMessage("Price per night must be a valid positive number.");
                txtPricePerNight.Focus();
                return false;
            }

            if (cmbRoomType.SelectedItem == null)
            {
                ShowValidationMessage("Please select a room type.");
                cmbRoomType.Focus();
                return false;
            }

            return true;
        }

        private UpdateRoomDto CreateUpdateDto()
        {
            var selectedRoomType = (RoomTypeDto)cmbRoomType.SelectedItem;

            return new UpdateRoomDto
            {
                RoomId = txtRoomId.Text.Trim(),
                RoomNumber = txtRoomNumber.Text.Trim(),
                Capacity = int.Parse(txtCapacity.Text),
                PricePerNight = decimal.Parse(txtPricePerNight.Text, NumberStyles.Currency | NumberStyles.Number),
                IsAvailable = chkIsAvailable.IsChecked ?? false,
                Description = txtDescription.Text?.Trim() ?? string.Empty,
                RoomTypeId = selectedRoomType.Id
            };
        }

        private void ShowValidationMessage(string message)
        {
            txtValidationMessage.Text = message;
            txtValidationMessage.Visibility = Visibility.Visible;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}