using AutoMapper;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace HotelBookingAPI.Services
{
    public class ReviewService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IGenericRepository<Review> _reviewRepository = unitOfWork.GetRepository<Review>();
        private readonly IGenericRepository<Room> _roomRepository = unitOfWork.GetRepository<Room>();
        private readonly IGenericRepository<User> _userRepository = unitOfWork.GetRepository<User>();
        private readonly IMapper _mapper = mapper;

        public async Task<(IEnumerable<Review> Items, int TotalCount)> GetAllAsync(
            Expression<Func<Review, bool>>? filter = null,
            Func<IQueryable<Review>, IOrderedQueryable<Review>>? orderBy = null)
        {
            return await _reviewRepository.GetAllAsync(filter, orderBy);
        }

        public async Task<Review?> GetByIdAsync(Guid reviewId)
        {
            return await _reviewRepository.GetByIdAsync(reviewId);
        }

        public async Task<double> GetAverageRatingByRoomIdAsync(Guid roomId)
        {
            var (reviews, _) = await _reviewRepository.GetAllAsync(r => r.RoomId == roomId);
            if (!reviews.Any())
                return 0;

            return Math.Round(reviews.Average(r => r.Rating), 2);
        }

        public async Task<Dictionary<double, int>> GetRatingDistributionByRoomIdAsync(Guid roomId)
        {
            var (reviews, _) = await _reviewRepository.GetAllAsync(r => r.RoomId == roomId);

            var distribution = new Dictionary<double, int>();

            foreach (var review in reviews)
            {
                double roundedRating = Math.Round(review.Rating * 2, MidpointRounding.AwayFromZero) / 2.0;

                if (distribution.ContainsKey(roundedRating))
                    distribution[roundedRating]++;
                else
                    distribution[roundedRating] = 1;
            }

            return distribution;
        }

        public async Task<int> CreateReviewAsync(CreateReviewDto dto, Guid userId)
        {
            var review = _mapper.Map<Review>(dto);
            review.UserId = userId;
            await _reviewRepository.AddAsync(review);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdateReviewAsync(UpdateReviewDto dto)
        {
            var review = await _reviewRepository.GetByIdAsync(dto.ReviewId)
                ?? throw new KeyNotFoundException("Review not found.");

            if (dto.Rating.HasValue && (dto.Rating < 1 || dto.Rating > 5))
                throw new ArgumentException("Rating must be between 1 and 5.");
            _mapper.Map(dto, review);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> DeleteReviewAsync(Guid reviewId)
        {
            if (reviewId == Guid.Empty)
                throw new ArgumentException("Review ID cannot be empty.");

            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
                throw new KeyNotFoundException("Review not found.");
            await _reviewRepository.DeleteAsync(reviewId);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> DeleteReviewWhereAsync(Expression<Func<Review, bool>> filter)
        {
            await _reviewRepository.DeleteWhereAsync(filter);
            return await _unitOfWork.SaveChangesAsync();
        }

        public IQueryable<ReviewResponseDto> GetAllReviewOdata()
        {
            var (review, _) = _reviewRepository.GetAllAsync().Result;

            var reviewDto = review.Select(r =>
            {
                var reviewDto = _mapper.Map<ReviewResponseDto>(r);
                return reviewDto;
            });

            return reviewDto.AsQueryable();
        }
    
    public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByRoomIdWithUserInfoAsync(Guid roomId)
        {
            var (reviews, _) = await _reviewRepository.GetAllAsync(r => r.RoomId == roomId);

            var reviewDtos = new List<ReviewResponseDto>();

            foreach (var review in reviews)
            {
                var reviewDto = _mapper.Map<ReviewResponseDto>(review);

                var user = await _userRepository.GetByIdAsync(review.UserId);
                if (user != null)
                {
                    reviewDto.UserName = user.UserName;
                    reviewDto.UserEmail = user.Email;
                }

                reviewDtos.Add(reviewDto);
            }

            return reviewDtos;
        }
    }
}