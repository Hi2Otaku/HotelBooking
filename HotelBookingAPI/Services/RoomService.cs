using AutoMapper;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Linq.Expressions;

namespace HotelBookingAPI.Services
{
    public class RoomService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Room> _roomRepository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<RoomType> _roomTypeRepository;
        private readonly IGenericRepository<Review> _reviewRepository;

        public RoomService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _roomRepository = unitOfWork.GetRepository<Room>();
            _mapper = mapper;
            _roomTypeRepository = unitOfWork.GetRepository<RoomType>();
            _reviewRepository = unitOfWork.GetRepository<Review>();
        }

        public async Task<Room?> GetByIdAsync(Guid roomId)
        {
            return await _roomRepository.GetByIdAsync(roomId);
        }

        public async Task<Room?> GetByRoomIdAsync(string roomId)
        {
            var (rooms, _) = await _roomRepository.GetAllAsync(r => r.RoomId == roomId);
            return rooms.FirstOrDefault();
        }

        public async Task<Room?> GetByRoomNumberAsync(string roomNumber)
        {
            var (rooms, _) = await _roomRepository.GetAllAsync(r => r.RoomNumber == roomNumber);
            return rooms.FirstOrDefault();
        }

        public async Task<int> CreateRoomAsync(CreateRoomDto dto)
        {
            var room = _mapper.Map<Room>(dto);

            await _roomRepository.AddAsync(room);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdateRoomAsync(Guid roomId, UpdateRoomDto dto)
        {

            var room = await _roomRepository.GetByIdAsync(roomId)
                ?? throw new KeyNotFoundException("Could not find requested room.");

            _mapper.Map(dto, room);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> DeleteRoomAsync(Guid roomId)
        {

            var room = await _roomRepository.GetByIdAsync(roomId)
                ?? throw new KeyNotFoundException("Could not find requested room.");

            await _roomRepository.DeleteAsync(roomId);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> DeleteRoomWhereAsync(Expression<Func<Room, bool>>? filter)
        {
            if (filter == null) return 0;
            await _roomRepository.DeleteWhereAsync(filter);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdateRoomAvailabilityAsync(Guid roomId, UpdateRoomAvailabilityDto dto)
        {

            var room = await _roomRepository.GetByIdAsync(roomId)
                ?? throw new KeyNotFoundException("Could not find requested room.");

            room.IsAvailable = dto.IsAvailable;
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<RoomDto>> GetAllRoomsWithRatingAsync()
        {
            var (rooms, _) = await _roomRepository.GetAllAsync();
            var roomDtos = new List<RoomDto>();

            foreach (var room in rooms)
            {
                var roomDto = _mapper.Map<RoomDto>(room);
                var ratingStats = await GetRoomRatingStatsAsync(room.Id);
                roomDto.AverageRating = ratingStats.AverageRating;
                roomDto.TotalReviews = ratingStats.TotalReviews;
                roomDtos.Add(roomDto);
            }

            return roomDtos;
        }
        public async Task<RoomDto?> GetRoomWithRatingAsync(Guid roomId)
        {
            var room = await _roomRepository.GetByIdAsync(roomId);
            if (room == null) return null;

            var roomDto = _mapper.Map<RoomDto>(room);

            var ratingStats = await GetRoomRatingStatsAsync(roomId);
            roomDto.AverageRating = ratingStats.AverageRating;
            roomDto.TotalReviews = ratingStats.TotalReviews;

            return roomDto;
        }
        public async Task<IEnumerable<RoomDto>> GetTopRatedRoomsAsync(int count = 10, double minRating = 0)
        {
            var (rooms, _) = await _roomRepository.GetAllAsync();
            var roomDtos = new List<RoomDto>();

            foreach (var room in rooms)
            {
                var roomDto = _mapper.Map<RoomDto>(room);
                var ratingStats = await GetRoomRatingStatsAsync(room.Id);
                roomDto.AverageRating = ratingStats.AverageRating;
                roomDto.TotalReviews = ratingStats.TotalReviews;

                if (roomDto.AverageRating >= minRating && roomDto.TotalReviews > 0)
                    roomDtos.Add(roomDto);
            }

            return roomDtos
                .OrderByDescending(r => r.AverageRating)
                .ThenByDescending(r => r.TotalReviews)
                .Take(count);
        }

        public async Task<IEnumerable<RoomDto>> GetRoomsByMinRatingAsync(double minRating)
        {
            var (rooms, _) = await _roomRepository.GetAllAsync();
            var roomDtos = new List<RoomDto>();

            foreach (var room in rooms)
            {
                var roomDto = _mapper.Map<RoomDto>(room);
                var ratingStats = await GetRoomRatingStatsAsync(room.Id);
                roomDto.AverageRating = ratingStats.AverageRating;
                roomDto.TotalReviews = ratingStats.TotalReviews;

                if (roomDto.AverageRating >= minRating && roomDto.TotalReviews > 0)
                    roomDtos.Add(roomDto);
            }

            return roomDtos.OrderByDescending(r => r.AverageRating);
        }

        public async Task<(double AverageRating, int TotalReviews)> GetRoomRatingStatsAsync(Guid roomId)
        {
            var (reviews, _) = await _reviewRepository.GetAllAsync(r => r.RoomId == roomId);
            if (!reviews.Any())
                return (0, 0);

            return (Math.Round(reviews.Average(r => r.Rating), 2), reviews.Count());
        }

        public IQueryable<RoomDto> GetRoomsAsQueryableWithRating()
        {
            var (rooms, _) = _roomRepository.GetAllAsync().Result;

            var roomDtos = rooms.Select(room =>
            {
                var roomDto = _mapper.Map<RoomDto>(room);

                roomDto.AverageRating = GetRoomRatingStatsAsync(room.Id).Result.AverageRating;
                roomDto.TotalReviews = GetRoomRatingStatsAsync(room.Id).Result.TotalReviews;
                return roomDto;
            });

            return roomDtos.AsQueryable();
        }

        public async Task<IEnumerable<RoomLiteDto>> GetAllRoomsLite()
        {
            var result = await _roomRepository.GetAllAsync();
            var roomLiteDtos = _mapper.Map<IEnumerable<RoomLiteDto>>(result.Items);
            return roomLiteDtos;
        }
    }
}