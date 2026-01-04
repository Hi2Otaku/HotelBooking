using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using HotelBookingAPI.Models.Entities;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO;
using Microsoft.AspNetCore.OData.Query;
using HotelBookingAPI.Services;
using AutoMapper;

namespace HotelBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly RoomService _roomService;
        private readonly ReviewService _reviewService;
        private readonly IMapper _mapper;

        public RoomController(RoomService roomService, ReviewService reviewService, IMapper mapper)
        {
            _roomService = roomService;
            _reviewService = reviewService;
            _mapper = mapper;
        }

        [HttpGet("GetAll")]
        [EnableQuery]
        public async Task<IActionResult> GetAll()
        {
            var roomDtos = await _roomService.GetAllRoomsWithRatingAsync();
            return Ok(roomDtos.AsQueryable());
        }

        [HttpGet("~/odata/Room")]
        [EnableQuery]
        public IActionResult OData()
        {
            var query = _roomService.GetRoomsAsQueryableWithRating();
            return Ok(query);
        }

        [HttpGet("GetById/{roomId:guid}")]
        public async Task<IActionResult> GetById(Guid roomId)
        {
            var result = await _roomService.GetByIdAsync(roomId);

            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("GetByRoomId/{roomId}")]
        public async Task<IActionResult> GetByRoomId(string roomId)
        {
            var result = await _roomService.GetByRoomIdAsync(roomId);

            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("GetByRoomNumber/{roomNumber}")]
        public async Task<IActionResult> GetByRoomNumber(string roomNumber)
        {
            var result = await _roomService.GetByRoomNumberAsync(roomNumber);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("GetWithRating/{roomId:guid}")]
        public async Task<IActionResult> GetWithRating(Guid roomId)
        {
            var result = await _roomService.GetRoomWithRatingAsync(roomId);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("GetTopRated")]
        [EnableQuery]
        public async Task<IActionResult> GetTopRated(int count = 10, double minRating = 0)
        {
            var result = await _roomService.GetTopRatedRoomsAsync(count, minRating);
            return Ok(result.AsQueryable());
        }

        [HttpGet("GetByMinRating")]
        [EnableQuery]
        public async Task<IActionResult> GetByMinRating(double minRating)
        {
            var result = await _roomService.GetRoomsByMinRatingAsync(minRating);
            return Ok(result.AsQueryable());
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _roomService.CreateRoomAsync(dto);
                return Ok(new { success = true, message = "Room created successfully" });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { success = false, message = $"{ex.GetType().Name}: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(Guid roomId, [FromBody] UpdateRoomDto dto)
        {
            try
            {
                await _roomService.UpdateRoomAsync(roomId, dto);
                return Accepted(dto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(Guid roomId)
        {
            try
            {
                await _roomService.DeleteRoomAsync(roomId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }
        }

        [HttpDelete("DeleteWhere")]
        public async Task<IActionResult> DeleteWhere(
            string? filterBy,
            string? searchTerm)
        {
            if (string.IsNullOrEmpty(filterBy) || string.IsNullOrEmpty(searchTerm))
            {
                return BadRequest("FilterBy and SearchTerm are required");
            }

            Expression<Func<Room, bool>>? filter = ExpressionBuilder.BuildFilterExpression<Room>(filterBy, searchTerm);
            await _roomService.DeleteRoomWhereAsync(filter);

            return NoContent();
        }

        [HttpPut("UpdateAvailability")]
        public async Task<IActionResult> UpdateAvailability(Guid roomId, [FromBody] UpdateRoomAvailabilityDto dto)
        {
            try
            {
                await _roomService.UpdateRoomAvailabilityAsync(roomId, dto);
                return Accepted();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }
        }

        [HttpGet("GetAllRoomsLite")]
        public async Task<IActionResult> GetAllRoomLite()
        {
            var result = await _roomService.GetAllRoomsLite();
            return new JsonResult(Ok(result));
        }
    }
}