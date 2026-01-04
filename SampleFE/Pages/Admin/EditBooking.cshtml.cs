using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.ComponentModel.DataAnnotations;

namespace SampleFE.Pages.Admin
{
    public class EditBookingModel : PageModel
    {
        private readonly ApiClientService _apiClient;
        public RoomBookingDto Booking { get; set; }
        public User Guest { get; set; }
        public RoomDto Room { get; set; }
        public Guid BookingId { get; set; }
        [BindProperty]
        public UpdateRoomBookingDto BookingUpdate { get; set; }
        public EditBookingModel(ApiClientService apiClient) => _apiClient = apiClient;

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            BookingId = id;
            var bookings = await _apiClient.GetAllRoomBookingsODataAsync($"$filter=id eq {id}");
            Booking = bookings.FirstOrDefault();
            if (Booking != null)
            {
                var guests = await _apiClient.GetUsersOdataAsync($"$filter=id eq {Booking.UserId}");
                Guest = guests.FirstOrDefault();
                var rooms = await _apiClient.GetAllRoomsODataAsync($"$filter=id eq {Booking.RoomId}");
                Room = rooms.FirstOrDefault();
            }

            if (!(Booking != null && Guest != null && Room != null))
            {
                return NotFound();
            }
            
            Enum.TryParse(Booking.BookingStatus.ToString(), out BookingStatus bookingStatus);

            BookingUpdate = new UpdateRoomBookingDto { bookingId = id, BookingStatus = bookingStatus, CheckInDate = Booking.CheckInDate, CheckOutDate = Booking.CheckOutDate };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var bookings = await _apiClient.GetAllRoomBookingsODataAsync($"$filter=id eq {BookingId}");
                Booking = bookings.FirstOrDefault();
                if (Booking != null)
                {
                    var guests = await _apiClient.GetUsersOdataAsync($"$filter=id eq {Booking.UserId}");
                    Guest = guests.FirstOrDefault();
                    var rooms = await _apiClient.GetAllRoomsODataAsync($"$filter=id eq {Booking.RoomId}");
                    Room = rooms.FirstOrDefault();
                } // Reload data if model is invalid
                return Page();
            }

            await _apiClient.UpdateBookingAsync(BookingUpdate);

            return RedirectToPage("/Admin/Bookings");
        }

        //    private readonly MockDataService _data;
        //    public RoomBooking Booking { get; set; }
        //    public User Guest { get; set; }
        //    public Room Room { get; set; }

        //    [BindProperty]
        //    public BookingUpdateModel BookingUpdate { get; set; }

        //    public class BookingUpdateModel
        //    {
        //        public Guid BookingId { get; set; }
        //        [Required]
        //        public BookingStatus NewStatus { get; set; }
        //    }

        //    public EditBookingModel(MockDataService data) => _data = data;

        //    private bool LoadBookingData(Guid id)
        //    {
        //        Booking = _data.GetBookingById(id);
        //        if (Booking != null)
        //        {
        //            Guest = _data.GetUserById(Booking.UserId);
        //            Room = _data.GetRoomById(Booking.RoomId);
        //        }
        //        return Booking != null && Guest != null && Room != null;
        //    }

        //    public IActionResult OnGet(Guid id)
        //    {
        //        if (!LoadBookingData(id)) return NotFound();

        //        BookingUpdate = new BookingUpdateModel { NewStatus = Booking.BookingStatus };
        //        return Page();
        //    }

        //    public IActionResult OnPost()
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            LoadBookingData(BookingUpdate.BookingId); // Reload data if model is invalid
        //            return Page();
        //        }

        //        _data.UpdateBookingStatus(BookingUpdate.BookingId, BookingUpdate.NewStatus);

        //        return RedirectToPage("/Admin/Bookings");
        //    }
        //}

    }
}

