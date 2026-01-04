using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using VNPAY.NET;
using VNPAY.NET.Enums;
using VNPAY.NET.Models;
using VNPAY.NET.Utilities;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
	[ApiController]
	public class BookingController : Controller
	{
		private readonly BookingService _bookingService;
        private readonly IConfiguration _configuration;
		private readonly IVnpay _vnpay;
        private readonly VnpayService _vnpayService;
		private const string callbackUrl = "https://localhost:7019/api/Booking/Callback";
		private const string frontendUrl = "https://localhost:7286/Booking/PaymentReturn";

        public BookingController(BookingService bookingService, IConfiguration configuration)
		{
			_bookingService = bookingService;
			_configuration = configuration;

			_vnpay = new Vnpay();
			_vnpayService = new VnpayService(_vnpay, _configuration, callbackUrl);
        }

        [HttpGet]
		public async Task<IActionResult> GetAll(
			string? filterBy = null,
			string? searchTerm = null,
			string? orderBy = null,
			bool descending = false)
		{
			var filter = ExpressionBuilder.BuildFilterExpression<RoomBooking>(filterBy, searchTerm);
			var orderExpression = ExpressionBuilder.BuildOrderExpression<RoomBooking>(orderBy, descending);

			var result = await _bookingService.GetAllAsync(filter, orderExpression);

			return Ok(result.Items);
		}

		[HttpGet]
		public async Task<IActionResult> GetPaged(
			int page = 1,
			int size = 10,
			string? filterBy = null,
			string? searchTerm = null,
			string? orderBy = null,
			bool descending = false)
		{
			var filter = ExpressionBuilder.BuildFilterExpression<RoomBooking>(filterBy, searchTerm);
			var orderExpression = ExpressionBuilder.BuildOrderExpression<RoomBooking>(orderBy, descending);

			var result = await _bookingService.GetPagedAsync(page, size, filter, orderExpression);

			return Ok(result);
		}

		[HttpGet("{bookingId}")]
		public async Task<IActionResult> Get(Guid bookingId)
		{
			var result = await _bookingService.GetByIdAsync(bookingId);

			if (result == null)
			{
				return NotFound();
			}

			return Ok(result);
		}	

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] RoomBookingDto dto)
		{
			if (dto == null)
			{
				return BadRequest("Booking data is required.");
			}

			var result = await _bookingService.CreateRoomBookingAsync(dto);
			return CreatedAtAction(nameof(Get), new { bookingId = result }, dto);
		}

		[HttpPut("{bookingId}")]
		public async Task<IActionResult> Update(Guid bookingId, [FromBody] UpdateRoomBookingDto dto)
		{
			if (dto == null)
			{
				return BadRequest("Booking data is required.");
			}

			try
			{
				var result = await _bookingService.UpdateRoomBookingAsync(dto);
				return Ok(result);
			}
			catch (KeyNotFoundException)
			{
				return NotFound("Booking not found.");
			}
		}

		[HttpDelete("{bookingId}")]
		public async Task<IActionResult> Delete(Guid bookingId)
		{
			try
			{
				var result = await _bookingService.DeleteRoomBookingAsync(bookingId);
				return Ok(result);
			}
			catch (KeyNotFoundException)
			{
				return NotFound("Booking not found.");
			}
		}

		[HttpDelete]
		public async Task<IActionResult> DeleteWhere([FromQuery] string filterBy, [FromQuery] string searchTerm)
		{
			var filter = ExpressionBuilder.BuildFilterExpression<RoomBooking>(filterBy, searchTerm);

			if (filter == null)
			{
				return BadRequest("Invalid filter parameters.");
			}

			var result = await _bookingService.DeleteRoomBookingWhereAsync(filter);
			return Ok(result);
		}

		[HttpGet("~/odata/Booking")]
		[EnableQuery]
		public async Task<IActionResult> Odata()
		{
			var query = _bookingService.GetAllRoomBookingsOdata();
			return Ok(query);
        }

        [HttpGet]
        public async Task<IActionResult> GetBookingByUserId(Guid userId)
        {
			var query = await _bookingService.GetBookingByUserId(userId);
            return Ok(query);
        }

		[HttpGet]
		public async Task<ActionResult<string>> CreatePaymentUrl(double moneyToPay, string description)
		{
			try
			{
				var ipAddress = NetworkHelper.GetIpAddress(HttpContext);

				var request = new PaymentRequest
				{
					PaymentId = DateTime.Now.Ticks,
					Money = moneyToPay * 25000,
					Description = description,
					IpAddress = ipAddress,
					BankCode = BankCode.ANY,
					CreatedDate = DateTime.Now,
					Currency = Currency.VND,
					Language = DisplayLanguage.Vietnamese
				};

				var paymentUrl = _vnpayService.GetPaymentUrl(request);

				return Created(paymentUrl, paymentUrl);
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpGet]
		public async Task<IActionResult> Callback()
		{
			if (Request.QueryString.HasValue)
			{
				try
				{
					var paymentResult = _vnpayService.GetPaymentResult(Request.Query);
					var resultDescription = $"{paymentResult.PaymentResponse.Description}. {paymentResult.TransactionStatus.Description}.";

					if (paymentResult.IsSuccess)
					{
                        await _bookingService.HandlePaymentResultAsync(Request.Query);
						return Redirect($"{frontendUrl}?statusCode=200");
                        return Ok(resultDescription);
					}
                    return Redirect($"{frontendUrl}?statusCode=400");
                    // redirect ve trang thanh toan that bai
                    return BadRequest(resultDescription);
				}
				catch (Exception ex)
				{
                    return Redirect($"{frontendUrl}?statusCode=400");
                    return BadRequest(ex.Message);
				}
			}

			return NotFound("Payment info not found");
		}
	}
}
