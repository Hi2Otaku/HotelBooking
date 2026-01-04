using Microsoft.AspNetCore.Mvc;
using HotelBookingAPI.Services;
using System.ComponentModel.DataAnnotations;
using HotelBookingAPI.Models.Entities;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Application.Services;
using AutoMapper;

namespace HotelBookingAPI.Controllers
{
    [ApiController]
    public class ReviewController(ReviewService reviewService, RoomService roomService, IMapper mapper) : ControllerBase
    {
        private readonly ReviewService _reviewService = reviewService;
        private readonly RoomService _roomService = roomService;
        private readonly IMapper _mapper = mapper;

        [HttpGet("api/Review/GetAll")]
        [EnableQuery]
        public async Task<IActionResult> GetAll()
        {
            var allReviews = await _reviewService.GetAllAsync();
            var reviewDtos = _mapper.Map<IEnumerable<ReviewResponseDto>>(allReviews.Items);
            return Ok(reviewDtos.AsQueryable());
        }

        [HttpGet("odata/Review")]
        [EnableQuery]
        public async Task<IActionResult> OData()
        {
            var allReviews = await _reviewService.GetAllAsync();
            var reviewDtos = _mapper.Map<IEnumerable<ReviewResponseDto>>(allReviews.Items);
            return Ok(reviewDtos.AsQueryable());
        }

        [HttpGet("api/Review/GetById")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewById(Guid reviewId)
        {
            var result = await _reviewService.GetByIdAsync(reviewId);

            if (result == null)
            {
                return NotFound("Review not found.");
            }

            var reviewDto = _mapper.Map<ReviewResponseDto>(result);
            return Ok(reviewDto);
        }

        [HttpGet("api/Review/GetAverageRating/{roomId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAverageRating(Guid roomId)
        {
            var result = await _reviewService.GetAverageRatingByRoomIdAsync(roomId);
            return Ok(new { RoomId = roomId, AverageRating = result });
        }

        [HttpGet("api/Review/GetRoomRatingStats/{roomId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetRoomRatingStats(Guid roomId)
        {
            var result = await _roomService.GetRoomRatingStatsAsync(roomId);
            return Ok(new
            {
                RoomId = roomId,
                AverageRating = result.AverageRating,
                TotalReviews = result.TotalReviews
            });
        }
        [HttpGet("api/Review/GetByRoomIdMB/{roomId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewsByRoomIdMB(Guid roomId)
        {
            var reviewDtos = await _reviewService.GetReviewsByRoomIdWithUserInfoAsync(roomId);
            return Ok(reviewDtos);
        }
        [HttpGet("api/Review/GetRatingDistribution/{roomId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetRatingDistribution(Guid roomId)
        {
            var result = await _reviewService.GetRatingDistributionByRoomIdAsync(roomId);
            return Ok(new { RoomId = roomId, RatingDistribution = result });
        }

        [HttpPost("api/Review/Create")]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            try
            {
                var userIdClaim = User.FindFirst("UserId") ??
                                 User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier) ??
                                 User.FindFirst("sub");

                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
                {
                    var allClaims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();

                    return Unauthorized(new { message = "User not authenticated", claims = allClaims });
                }

                await _reviewService.CreateReviewAsync(dto, userId);
                return Ok(new { success = true, message = "Review created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("api/Review/Update")]
        public async Task<IActionResult> Update([FromBody] UpdateReviewDto dto)
        {
            try
            {
                await _reviewService.UpdateReviewAsync(dto);
                return Accepted(dto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.GetType().Name}: {ex.Message}");
            }
        }

        [HttpDelete("api/Review/Delete/{reviewId:guid}")]
        public async Task<IActionResult> Delete(Guid reviewId)
        {
            try
            {
                await _reviewService.DeleteReviewAsync(reviewId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }
        }

        [HttpGet("api/Review/GetByRoomId/{roomId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewsByRoomId(Guid roomId)
        {
            var (reviews, _) = await _reviewService.GetAllAsync(r => r.RoomId == roomId);
            var reviewDtos = _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
            return Ok(reviewDtos);
        }

        [HttpDelete("api/Review/DeleteWhere")]
        public async Task<IActionResult> DeleteWhere(
            string filterBy,
            string searchTerm)
        {
            Expression<Func<Review, bool>>? filter = ExpressionBuilder.BuildFilterExpression<Review>(filterBy, searchTerm);

            await _reviewService.DeleteReviewWhereAsync(filter);

            return NoContent();
        }
    }
}