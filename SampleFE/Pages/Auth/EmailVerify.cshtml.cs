using HotelBookingAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace SampleFE.Pages.Auth
{
    public class EmailVerifyModel : PageModel
    {
        private readonly ApiClientService _apiClient;

        public string Message { get; set; }

        public EmailVerifyModel(ApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

		public async Task<IActionResult> OnGet(string? Email)
        {
			if (User.Identity.IsAuthenticated)
			{
				return RedirectToPage("/Index");
			}

			if (string.IsNullOrEmpty(Email))
            {
                ModelState.AddModelError(string.Empty, "Email is required for verification.");
                return Page();
            }

            var listUser = _apiClient.GetUsersOdataAsync($"$filter=Email eq '{Email}'").Result;

            var user = listUser.FirstOrDefault();            
            user.EmailConfirmed = true;

            var updateEmailConfirm = new UpdateEmailConfirmDto
            {
                Id = user.Id,
                Email = user.Email,
                EmailConfirmed = true
            };

            var response = await _apiClient.UpdateEmailConfirm(updateEmailConfirm);

            // Here you would typically call a service to verify the email.
            // For demonstration, we will just set a success message.
            if (response.IsSuccessStatusCode)
            {
                Message = $"Email {Email} has been successfully verified. You can now log in.";
            }
            return Page();
        }
    }
}
