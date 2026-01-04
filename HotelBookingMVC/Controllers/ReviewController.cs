using HotelBookingMVC.Services;
using Microsoft.AspNetCore.Mvc;
using HotelBookingMVC.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace HotelBookingMVC.Controllers
{
    public class ReviewController(ReviewService reviewService) : Controller
    {
        private readonly ReviewService _reviewService = reviewService;

        [HttpGet]
        public async Task<IActionResult> GetReviewsByRoom([FromQuery] Guid roomId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByRoomIdAsync(roomId);
                return Ok(new
                {
                    reviews = reviews,
                    totalReviews = reviews.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                // Lấy userId từ current user claims
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
                {
                    return Json(new { success = false, message = "User not authenticated" });
                }

                // Thêm userId vào model trước khi gọi API
                model.UserId = userId;

                var result = await _reviewService.CreateReviewAsync(model);
                if (result)
                {
                    return Json(new { success = true, message = "Review created successfully." });
                }
                return Json(new { success = false, message = "Failed to create review." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReview([FromBody] DeleteReviewRequest request)
        {
            try
            {
                if (request == null || request.ReviewId == Guid.Empty)
                {
                    return Json(new { success = false, message = "Invalid review ID" });
                }

                var result = await _reviewService.DeleteReviewAsync(request.ReviewId);
                if (result)
                {
                    return Json(new { success = true, message = "Review deleted successfully." });
                }
                return Json(new { success = false, message = "Failed to delete review." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class DeleteReviewRequest
    {
        public Guid ReviewId { get; set; }
    }
}