
using HotelBookingAPI.Models.DTO.ServiceBooking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;
using System.Security.Claims;

namespace SampleFE.Pages.Rooms
{
    public class DetailsModel : PageModel
    {
        private readonly ApiClientService _apiClient;
        public RoomDto Room { get; private set; }
        public bool CanUserReview { get; private set; } = false;
        public IEnumerable<ReviewResponseDto> Reviews { get; private set; } = Enumerable.Empty<ReviewResponseDto>();
        public IEnumerable<ServiceDto> AssignedServices { get; private set; } = Enumerable.Empty<ServiceDto>();
        public IEnumerable<ImageDto> Images { get; private set; } = Enumerable.Empty<ImageDto>();

        [BindProperty]
        public BookingInputModel Booking { get; set; }

        [BindProperty]
        public ReviewInputModel NewReview { get; set; }
        public class ReviewInputModel
        {
            public Guid RoomId { get; set; }
            [Required]
            public double Rating { get; set; }
            [Required, StringLength(500)]
            public string Content { get; set; }
        }
        public class BookingInputModel
        {
            public Guid RoomId { get; set; }
            [Required, DataType(DataType.Date)]
            public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);
            [Required, DataType(DataType.Date)]
            public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(2);
            public IEnumerable<ServiceInputModel> serviceInputs { get; set; }
        }

        public class ServiceInputModel
        {
            public Service service { get; set; }
            public bool isChecked { get; set; }
        }

        public DetailsModel(ApiClientService apiClient) => _apiClient = apiClient;
        private async Task LoadPageData(Guid id, string? errorMessage)
        {
            if (errorMessage != null && errorMessage.Trim() != "")
            {
                ModelState.AddModelError(string.Empty, errorMessage);
            }

            Room = await _apiClient.GetRoomByIdAsync(id);
            if (Room != null)
            {
                var review = await _apiClient.GetReviewsByRoomIdAsync(Room.Id);

                var users = await _apiClient.GetUsersOdataAsync();

                var image = await _apiClient.GetImagesByRoomIdAsync(Room.Id);

                Images = image;

                var reviewList = new List<ReviewResponseDto>();
                foreach (var rawview in review)
                {
                    var rev = rawview;

                    var user = users.FirstOrDefault(x => x.Id == rev.UserId);
                    rev.UserName = user.UserName;

                    reviewList.Add(rev);
                }

                Reviews = reviewList;

                AssignedServices = Room.Services;


                var input = User.FindFirstValue("UserId");
                if (input != null)
                {
                    var userId = Guid.Parse(input);

                    var odataQuery = $"$filter=userId eq {userId} and roomId eq {Room.Id}";
                    var userBookings = await _apiClient.GetAllRoomBookingsODataAsync(odataQuery);

                    if (userBookings.Any())
                    {
                        CanUserReview = true;
                    }

                }

            }
        }
        public async Task<IActionResult> OnGetAsync(Guid id, string? errorMessage)
        {
            await LoadPageData(id, errorMessage);

            return Room == null ? NotFound() : Page();
        }

        [Authorize]
        public async Task<IActionResult> OnPostBookRoom()
        {
            Room = await _apiClient.GetRoomByIdAsync(Booking.RoomId);
            if (Room == null) return NotFound();

            if (Booking.CheckOutDate <= Booking.CheckInDate)
            {
                ModelState.AddModelError("Booking.CheckOutDate", "Check-out date must be after the check-in date.");
            }

            if (!Room.IsAvailable)
            {
                TempData["ErrorMessage"] = $"Sorry, Room {Room.RoomNumber} is no longer available. Please choose another room.";
                return RedirectToPage("/Rooms/Index");
            }
            if (Booking.CheckInDate < DateTime.Today)
            {
                ModelState.AddModelError("Booking.CheckInDate", "Check-in date cannot be in the past.");
            }
            if (Booking.CheckOutDate < DateTime.Today)
            {
                ModelState.AddModelError("Booking.CheckOutDate", "Check-out date cannot be in the past.");
            }

            Console.WriteLine(ModelState.Keys.Contains("Content"));

            ModelState.Remove(ModelState.Keys.FirstOrDefault(x => x.Contains("Content")));
            ModelState.Remove(ModelState.Keys.FirstOrDefault(x => x.Contains("Booking.serviceInputs")));

            if (!ModelState.IsValid)
            {
                return RedirectToPage(new { id = Booking.RoomId });
            }

            // Check if the room is available for the selected dates
            bool isAvailable = await _apiClient.IsRoomAvailableForDates(Booking.RoomId, Booking.CheckInDate, Booking.CheckOutDate);
            if (isAvailable == false)
            {
                ModelState.AddModelError(string.Empty, "Sorry, this room is already booked for the selected dates. Please try different dates.");
                return RedirectToPage(new { id = Booking.RoomId, errorMessage = "Sorry, this room is already booked for the selected dates. Please try different dates." });
                return Page(); // Return to page to show form-level errors
            }

            var userId = Guid.Parse(User.FindFirstValue("UserId"));
            var numberOfNights = (Booking.CheckOutDate - Booking.CheckInDate).Days;
            var totalPrice = numberOfNights * Room.PricePerNight;

            var newBooking = new RoomBookingDto
            {
                RoomId = Booking.RoomId,
                UserId = userId,
                CheckInDate = Booking.CheckInDate,
                CheckOutDate = Booking.CheckOutDate,
                TotalPrice = totalPrice,
                BookingStatus = 1 // Assuming 1 is the status for "Confirmed"
            };

            var response = await _apiClient.CreateBookingAsync(newBooking); // Assuming this method returns the created booking's ID            
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Booking failed. The room may no longer be available.");
                return RedirectToPage(new { id = Booking.RoomId, errorMessage = "Booking failed. The room may no longer be available." });
                return Page(); // Return to page to show booking error
            }

            var vnpayUrl = await _apiClient.CreatePaymentUrlAsync((double)totalPrice, Room.RoomId);

            return Redirect(vnpayUrl);

            var bodataQuery = $"$orderby=CreatedAt desc";
            var bookings = await _apiClient.GetAllRoomBookingsODataAsync(bodataQuery);
            var newBookingId = bookings.FirstOrDefault()?.Id ?? Guid.Empty;
            TempData["BookingId"] = newBookingId;
            return RedirectToPage("/Booking/BookingConfirmation");
        }
        [Authorize]
        public async Task<IActionResult> OnPostAddReview()
        {
            var userId = Guid.Parse(User.FindFirstValue("UserId"));
            var odataQuery = $"$filter=userId eq {userId}";
            var bookings = await _apiClient.GetAllRoomBookingsODataAsync(odataQuery);

            if (!bookings.Any() || bookings == null)
            {
                return Forbid();
            }

            ModelState.Remove(ModelState.Keys.FirstOrDefault(x => x.Contains("serviceInputs")));
            if (!ModelState.IsValid)
            {
                await LoadPageData(NewReview.RoomId, ""); // Thêm await
                return Page();
            }

            var review = new CreateReviewDto
            {
                RoomId = NewReview.RoomId,               
                Rating = NewReview.Rating,
                Content = NewReview.Content
            };

            // Thêm error handling
            var response = await _apiClient.CreateReviewAsync(review);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Failed to create review: {errorContent}");
                await LoadPageData(NewReview.RoomId, "");
                return Page();
            }

            return RedirectToPage("/Rooms/Details", new { id = NewReview.RoomId });
        }

        public async Task<string> GetUserName(Guid userid)
        {
            var user = await _apiClient.GetUserByIdAsync(userid);

            var userName = user.UserName;

            return userName;
        }
    }
}