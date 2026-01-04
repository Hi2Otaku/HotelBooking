using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Models.Other;
using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ServiceController(ServiceService serviceService) : Controller
    {
        private readonly ServiceService _serviceService = serviceService;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _serviceService.GetAll();
            if (!result.IsNullOrEmpty()) return new JsonResult(Ok(result));
            else return new JsonResult(BadRequest());
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid serviceId)
        {
            var result = await _serviceService.Delete(serviceId);
            if (result) return new JsonResult(Ok(result));
            else return new JsonResult(BadRequest());
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody]UpdateServiceDto updateService)
        {
            var result = await _serviceService.Update(updateService);
            if (result) return new JsonResult(Ok(result));
            else return new JsonResult(BadRequest());
        }

        [HttpPost]

        public async Task<IActionResult> Create([FromBody]CreateServiceDto newService)
        {
            var result = await _serviceService.Create(newService);  
            return new JsonResult(Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetServiceById(Guid serviceId)
        {
            var result = await _serviceService.GetServiceById(serviceId);
            return new JsonResult(Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetServiceDetailById(Guid serviceId)
        {
            var result = await _serviceService.GetServiceDetailById(serviceId);
            return new JsonResult(Ok(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetServicesByRoomId(Guid roomId)
        {
            var result = await _serviceService.GetServicesByRoomId(roomId);
            return new JsonResult(Ok(result));
        }
        [HttpGet]
        public async Task<IActionResult> GetPaged(
    int page = 1,
    int size = 10,
    string? query = null,
    string? sortBy = null,
    string? status = null,
    string? order = "asc")
        {
            var queryFilter = ExpressionBuilder.BuildFilterExpression<Service>("all", query);
            var statusFilter = ExpressionBuilder.BuildFilterExpression<Service>("IsAvailable", status);

            var combinedFilter = ExpressionBuilder.CombineFilters(queryFilter, statusFilter);

            bool isDescending = order?.ToLower() == "desc";
            var orderExpression = ExpressionBuilder.BuildOrderExpression<Service>(sortBy, isDescending);

            var result = await _serviceService.GetPagedAsync(page, size, combinedFilter, orderExpression);
            return new JsonResult(Ok(result));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStatus([FromBody] ServiceStatusDto serviceStatusDto)
        {
            var result = await _serviceService.UpdateStatus(serviceStatusDto);
            if (result) return new JsonResult(Ok(result));
            else return new JsonResult(BadRequest());
        }

        [HttpPut]
        public async Task<IActionResult> AssignServicesToRoom(ServicesRoomDto servicesRoomDto)
        {
            var result = await _serviceService.AssignServicesToRoom(servicesRoomDto);
			return new JsonResult(Ok(result));			
		}

        [HttpPut]
        public async Task<IActionResult> AssignServiceToRoom(ServiceRoomDto serviceRoomDto)
        {
            var result = await _serviceService.AssignServiceToRoom(serviceRoomDto);
            return new JsonResult(Ok(result));
        }

        [HttpPut]
        public async Task<IActionResult> AssignToAllRooms([FromBody]Guid serviceId)
        {
            var result = await _serviceService.AssignToAllRooms(serviceId);
            return new JsonResult(Ok(result));
        }
        [HttpGet("~/odata/Service")]
        [EnableQuery]
        public async Task<IActionResult> Odata()
        {
            var query = _serviceService.GetAllServicesOdata();
            return Ok(query);
        }
    }
}
