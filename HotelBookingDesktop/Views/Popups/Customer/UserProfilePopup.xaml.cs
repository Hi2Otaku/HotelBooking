using HotelBookingDesktop.Interfaces;
using HotelBookingDesktop.Models.DTO;
using HotelBookingDesktop.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Windows;

namespace HotelBookingDesktop.Views.Popups.Customer
{
    public partial class UserProfilePopup : Window
    {
        private readonly UserService _userService;
        private readonly Guid _userId;

        public UserProfilePopup(Guid userId)
        {
            InitializeComponent();
            _userService = App.Services.GetRequiredService<UserService>(); ;
            _userId = userId;
            Loaded += UserProfileWindow_Loaded;
        }

        private async void UserProfileWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var profile = await _userService.GetProfileDetailsAsync(_userId);

                UsernameText.Text = profile.Username ?? string.Empty;
                EmailBox.Text = profile.Email ?? string.Empty;
                PhoneBox.Text = profile.PhoneNumber ?? string.Empty;
                BioBox.Text = profile.Bio ?? string.Empty;
                TwoFactorBox.IsChecked = profile.TwoFactorEnabled ?? false;
                LastActiveText.Text = profile.LastActive?.ToString("g") ?? "N/A";

                RolesList.ItemsSource = profile.Roles ?? [];
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load profile: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(EmailBox.Text))
                {
                    MessageBox.Show("Email cannot be empty.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var updateDto = new UpdateUserDto
                {
                    Id = _userId,
                    Bio = BioBox.Text.Trim(),
                    PhoneNumber = PhoneBox.Text.Trim()
                };

                await _userService.UpdateUserAsync(updateDto);

                MessageBox.Show("Profile updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update profile: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}