using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SampleFE.Pages.Booking
{
	public class PaymentReturnModel : PageModel
	{
		public int _statusCode { get; set; }
		public bool IsSuccess { get; set; } = false;
		[HttpGet]
        public async Task<IActionResult> OnGetAsync(int? statusCode)
		{                        
			if (statusCode == 200)
			{
				IsSuccess = true;
			}
            return Page();
		}
	}
}
