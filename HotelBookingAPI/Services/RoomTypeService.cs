using AutoMapper;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.Entities;
using System.Linq.Expressions;

namespace Application.Services
{
    public class RoomTypeService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IGenericRepository<RoomType> _roomTypeRepository = unitOfWork.GetRepository<RoomType>();
        private readonly IMapper _mapper = mapper;

        public async Task<RoomType?> GetByIdAsync(Guid roomTypeId)
        {
            return await _roomTypeRepository.GetByIdAsync(roomTypeId);
        }

        public async Task<IEnumerable<RoomType>> GetAllAsync()
        {
            var (roomTypes, _) = await _roomTypeRepository.GetAllAsync();
            return roomTypes;
        }


        public async Task<IEnumerable<RoomTypeDto>> GetAllRoomTypeDtosAsync()
        {
            var (roomTypes, _) = await _roomTypeRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RoomTypeDto>>(roomTypes);
        }

        public async Task<int> CreateRoomTypeAsync(CreateRoomTypeDto dto)
        {
            var roomType = _mapper.Map<RoomType>(dto);
            await _roomTypeRepository.AddAsync(roomType);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdateRoomTypeAsync(Guid roomTypeId, UpdateRoomTypeDto dto)
        {
            var roomType = await _roomTypeRepository.GetByIdAsync(roomTypeId)
                ?? throw new KeyNotFoundException("Could not find requested room type.");

            _mapper.Map(dto, roomType);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> DeleteRoomTypeAsync(Guid roomTypeId)
        {
            var roomType = await _roomTypeRepository.GetByIdAsync(roomTypeId)
                ?? throw new KeyNotFoundException("Could not find requested room type.");

            await _roomTypeRepository.DeleteAsync(roomTypeId);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> DeleteRoomTypeWhereAsync(Expression<Func<RoomType, bool>>? filter)
        {
            if (filter == null) return 0;

            await _roomTypeRepository.DeleteWhereAsync(filter);
            return await _unitOfWork.SaveChangesAsync();
        }

    }
}