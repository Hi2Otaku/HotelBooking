
﻿using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VNPAY.NET;
using VNPAY.NET.Enums;
using VNPAY.NET.Models;
using VNPAY.NET.Utilities;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ServiceBookingController : Controller
    {
        private readonly ServiceBookingService _serviceBookingService;

        private readonly VnpayService _vnpayService;
        private readonly IConfiguration _configuration;
        private readonly IVnpay _vnPay;
        private const string callbackUrl = "https://localhost:7019/api/ServiceBooking/Callback";

        public ServiceBookingController(ServiceBookingService serviceBookingService, IConfiguration configuration)
        {
            _serviceBookingService = serviceBookingService;
            _configuration = configuration;
            _vnPay = new Vnpay();
            _vnpayService = new VnpayService(_vnPay, _configuration, callbackUrl);
        }

        [HttpPost]
        public async Task<IActionResult> BookService([FromBody] OrderServiceCreateDto order)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.Parse(userIdStr);
            var result = await _serviceBookingService.OrderService(order, userId);
            return new JsonResult(Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _serviceBookingService.GetAllOrders();
            return new JsonResult(Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderByRoomBookingId(Guid serviceOrderId)
        {
            var result = await _serviceBookingService.GetAllOrdersByRoomBookingId(serviceOrderId);
            return new JsonResult(Ok(result));
        }
        [HttpPut]
        public async Task<IActionResult> ApproveService([FromBody] OrderApproveDto orders)
        {
            var result = await _serviceBookingService.ApproveOrders(orders);
            return new JsonResult(Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrdersByUserId(Guid userId)
        {
            var result = await _serviceBookingService.GetAllOrdersByUserId(userId);
            return new JsonResult(Ok(result));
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
                    Money = moneyToPay,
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
                        await _serviceBookingService.HandlePaymentResultAsync(Request.Query);
                        // redirect ve trang thanh toan thanh cong
                        return Ok(resultDescription);
                    }

                    // redirect ve trang thanh toan that bai
                    return BadRequest(resultDescription);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            return NotFound("Payment info not found");
        }
    }
}

