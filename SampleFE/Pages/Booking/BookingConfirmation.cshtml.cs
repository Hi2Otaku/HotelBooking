using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace SampleFE.Pages.Booking
{
    //[Authorize]
    //public class BookingConfirmationModel : PageModel
    //{
    //    private readonly MockDataService _data;
    //    public RoomBooking Booking { get; set; }
    //    public Room Room { get; set; }

    //    public BookingConfirmationModel(MockDataService data) => _data = data;

    //    public IActionResult OnGet()
    //    {
    //        if (TempData["BookingId"] is Guid bookingId)
    //        {
    //            Booking = _data.GetBookingById(bookingId);
    //            if (Booking != null)
    //            {
    //                Room = _data.GetRoomById(Booking.RoomId);
    //            }
    //        }

    //        return Booking == null ? RedirectToPage("/Index") : Page();
    //    }
    //}

    public class BookingConfirmationModel : PageModel
    {
        private readonly ApiClientService _apiClient;
        public RoomBookingDto Booking { get; set; }
        public RoomDto Room { get; set; }
        public BookingConfirmationModel(ApiClientService apiClient) => _apiClient = apiClient;
        public async Task<IActionResult> OnGetAsync()
        {
              if (TempData["BookingId"] is Guid bookingId)
            {
                var odataQuery = $"$filter=id eq {bookingId}";
                var Bookings = await _apiClient.GetAllRoomBookingsODataAsync(odataQuery);
                Booking = Bookings.FirstOrDefault();
                if (Booking != null)
                {
                    Room = await _apiClient.GetRoomByIdAsync(Booking.RoomId);
                }
            }

            return Booking == null ? RedirectToPage("/Index") : Page();
        }
    }

}
