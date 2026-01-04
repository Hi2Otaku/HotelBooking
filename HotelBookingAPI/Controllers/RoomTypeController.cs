using Application.Services;
using AutoMapper;
using HotelBookingAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
public class RoomTypeController(RoomTypeService roomTypeService, IMapper mapper) : ControllerBase
{
    private readonly RoomTypeService _roomTypeService = roomTypeService;
    private readonly IMapper _mapper = mapper;

    [HttpGet("api/RoomType/GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var roomTypes = await _roomTypeService.GetAllAsync();
        var roomTypeDtos = _mapper.Map<List<RoomTypeDto>>(roomTypes);
        return Ok(roomTypeDtos);
    }
}