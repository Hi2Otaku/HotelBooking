using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MimeKit;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.ComponentModel.DataAnnotations;

namespace HotelBooking.WebApp.Pages.Auth
{
    //public class RegisterModel : PageModel
    //{
    //    [BindProperty]
    //    public InputModel Input { get; set; }

    //    [TempData]
    //    public string Message { get; set; }

    //    public class InputModel
    //    {
    //        [Required, StringLength(100)]
    //        public string FullName { get; set; }
    //        [Required, EmailAddress]
    //        public string Email { get; set; }
    //        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
    //        public string Password { get; set; }
    //    }

    //    public IActionResult OnPost()
    //    {
    //        if (!ModelState.IsValid) return Page();
    //        Message = "Registration successful! Please log in.";
    //        return RedirectToPage("/Auth/Login");
    //    }
    //}

    public class RegisterModel : PageModel
    {
        private readonly ApiClientService _apiClient;
        public RegisterModel(ApiClientService apiClient) => _apiClient = apiClient;

        [BindProperty]
        public RegisterDto Input { get; set; } = new RegisterDto();

        [TempData]
        public string Message { get; set; }

		public IActionResult OnGet()
		{
			if (User.Identity.IsAuthenticated)
			{
				return RedirectToPage("/Index");
			}
			return Page();
		}
		public async Task SendEmailAsync(string toEmail)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("hi2otaku@gmail.com"));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = "Welcome to Hotel Azure";
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = $"<h1>Welcome {Input.UserName}!</h1><p>Thank you for registering at Hotel Azure. Please click the link below to activate your account:</p><a href='https://localhost:7286/Auth/EmailVerify?email={toEmail}'>Activate Account</a>"
            };

            using var smtp = new SmtpClient();
            try
            {
                // Kết nối đến máy chủ SMTP của bạn (ví dụ: Gmail, SendGrid,...)
                // smtp.gmail.com, port 587 cho Gmail
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                // Xác thực tài khoản email dùng để gửi
                await smtp.AuthenticateAsync("hi2otaku@gmail.com", "qxwl cfcr yexn gcmm");

                await smtp.SendAsync(email);
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var response = await _apiClient.RegisterAsync(Input);

            if (response.IsSuccessStatusCode)
            {                
                Message = "An Email has been send to your Email Address. Please check and active your account.";
                SendEmailAsync(Input.Email);
                return RedirectToPage("/Auth/Login");
            }

            // A more robust solution would read the error message from the API response body.
            ModelState.AddModelError(string.Empty, "Registration failed. Please try again.");
            return Page();
        }
    }
}