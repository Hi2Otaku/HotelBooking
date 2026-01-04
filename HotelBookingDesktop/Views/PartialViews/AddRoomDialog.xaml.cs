using HotelBookingDesktop.Services;
using HotelBookingDesktop.Models.DTO;
using System.Windows;
using System.Windows.Controls;
using System.Globalization;

namespace HotelBookingDesktop.Views.Dialogs
{
    public partial class AddRoomDialog : Window
    {
        private readonly RoomService _roomService;
        private readonly RoomTypeService _roomTypeService;
        private List<RoomTypeDto> _roomTypes = new();

        public AddRoomDialog(RoomService roomService, RoomTypeService roomTypeService)
        {
            InitializeComponent();
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            Loaded += AddRoomDialog_Loaded;
        }

        private async void AddRoomDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadRoomTypesAsync();
        }

        private async Task LoadRoomTypesAsync()
        {
            try
            {
                _roomTypes = await _roomTypeService.GetAllAsync();
                cmbRoomType.ItemsSource = _roomTypes;
                cmbRoomType.DisplayMemberPath = "Description";
                cmbRoomType.SelectedValuePath = "Id";

                if (_roomTypes.Any())
                {
                    cmbRoomType.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading room types: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                btnSave.IsEnabled = false;
                btnSave.Content = "Saving...";

                var createRoomDto = new CreateRoomDto
                {
                    RoomId = txtRoomId.Text.Trim(),
                    RoomNumber = txtRoomNumber.Text.Trim(),
                    Capacity = int.Parse(txtCapacity.Text),
                    PricePerNight = decimal.Parse(txtPricePerNight.Text, CultureInfo.InvariantCulture),
                    Description = txtDescription.Text.Trim(),
                    IsAvailable = chkIsAvailable.IsChecked ?? true,
                    RoomTypeId = (Guid)cmbRoomType.SelectedValue
                };

                bool success = await _roomService.CreateRoomAsync(createRoomDto);

                if (success)
                {
                    MessageBox.Show("Room created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to create room. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while creating the room: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSave.IsEnabled = true;
                btnSave.Content = "Save";
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtRoomId.Text))
            {
                MessageBox.Show("Room ID is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtRoomId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Room Number is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtRoomNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCapacity.Text) || !int.TryParse(txtCapacity.Text, out int capacity) || capacity <= 0)
            {
                MessageBox.Show("Please enter a valid capacity (positive number).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCapacity.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPricePerNight.Text) || !decimal.TryParse(txtPricePerNight.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price per night (non-negative number).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPricePerNight.Focus();
                return false;
            }

            if (cmbRoomType.SelectedValue == null)
            {
                MessageBox.Show("Please select a room type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbRoomType.Focus();
                return false;
            }

            return true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void txtCapacity_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text, true);
        }

        private void txtPricePerNight_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text, false);
        }

        private bool IsTextAllowed(string text, bool integerOnly)
        {
            if (integerOnly)
            {
                return text.All(char.IsDigit);
            }
            else
            {
                return text.All(c => char.IsDigit(c) || c == '.' || c == ',');
            }
        }
    }
}