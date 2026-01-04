using AutoMapper;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using VNPAY.NET;

namespace HotelBookingAPI.Services
{
    public class BookingService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IGenericRepository<RoomBooking> _bookingRepository;
		private readonly IMapper _mapper;
		private readonly IVnpay _vnpay;
		private readonly VnpayService _vnpayService;
		private readonly IConfiguration _configuration;
		private const string callbackUrl = "https://localhost:7019/api/Booking/Callback";

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
		{
			_configuration = configuration;
            _unitOfWork = unitOfWork;
			_mapper = mapper;
			_bookingRepository = unitOfWork.GetRepository<RoomBooking>();
			_vnpay = new Vnpay();
			_vnpayService = new VnpayService(_vnpay, _configuration, callbackUrl);
        }

        public async Task<(IEnumerable<RoomBooking> Items, int TotalCount)> GetAllAsync(
			Expression<Func<RoomBooking, bool>>? filter = null,
			Func<IQueryable<RoomBooking>, IOrderedQueryable<RoomBooking>>? orderBy = null)
		{
			return await _bookingRepository.GetAllAsync(filter, orderBy);
		}

		public async Task<(IEnumerable<RoomBooking>, int totalCount)> FindAsync(
			Expression<Func<RoomBooking, bool>>? filter = null,
			Func<IQueryable<RoomBooking>, IOrderedQueryable<RoomBooking>>? orderBy = null)
		{
			return await _bookingRepository.GetPagedAsync(1, 10, filter, orderBy);
		}

		public async Task<IPagedResult<RoomBooking>> GetPagedAsync(
			int page = 1,
			int size = 10,
			Expression<Func<RoomBooking, bool>>? filter = null,
			Func<IQueryable<RoomBooking>, IOrderedQueryable<RoomBooking>>? orderBy = null)
		{
			var (items, totalCount) = await _bookingRepository.GetPagedAsync(page, size, filter, orderBy);
			return new PagedResult<RoomBooking>(items, totalCount, page, size);
		}

		public async Task<int> CreateRoomBookingAsync(RoomBookingDto dto)
		{
			var roomBooking = _mapper.Map<RoomBooking>(dto);
			await _bookingRepository.AddAsync(roomBooking);
			return await _unitOfWork.SaveChangesAsync();
		}

		public async Task<RoomBooking?> GetByIdAsync(Guid bookingId)
		{
			return await _bookingRepository.GetByIdAsync(bookingId);
		}

		public async Task<int> UpdateRoomBookingAsync(UpdateRoomBookingDto dto)
		{
			var roomBooking = await _bookingRepository.GetByIdAsync(dto.bookingId)
				?? throw new KeyNotFoundException("Could not find requested room booking.");

			roomBooking.BookingStatus = dto.BookingStatus;

			_mapper.Map(dto, roomBooking);
			return await _unitOfWork.SaveChangesAsync();
		}

		public async Task<int> DeleteRoomBookingAsync(Guid bookingId)
		{
			var roomBooking = await _bookingRepository.GetByIdAsync(bookingId)
				?? throw new KeyNotFoundException("Could not find requested room booking.");

			await _bookingRepository.DeleteAsync(roomBooking);
			return await _unitOfWork.SaveChangesAsync();
		}

		public async Task<int> DeleteRoomBookingWhereAsync(Expression<Func<RoomBooking, bool>> filter)
		{
			await _bookingRepository.DeleteWhereAsync(filter);
			return await _unitOfWork.SaveChangesAsync();
		}

		public IQueryable<RoomBookingDto> GetAllRoomBookingsOdata()
		{
			var (roomBooking, _) = _bookingRepository.GetAllAsync().Result;

			var roomBookingDto = roomBooking.Select(rb =>
			{
				var roomBookingDto = _mapper.Map<RoomBookingDto>(rb);
				return roomBookingDto;
			});

			return roomBookingDto.AsQueryable();
		}

        public async Task<IEnumerable<ProfileRoomBookingDto>> GetBookingByUserId(Guid userId)
		{
			var result = await _bookingRepository.GetAllWhereAsync(r => r.UserId == userId);
			var profileRoomBooking = _mapper.Map<IEnumerable<ProfileRoomBookingDto>>(result);
            return profileRoomBooking;
		}

		public async Task<bool> HandlePaymentResultAsync(IQueryCollection query)
		{
			var result = _vnpayService.GetPaymentResult(query);

			if (!result.IsSuccess) return false;

			// xu ly thanh toan thanh cong

			return true;
		}
	}
}
