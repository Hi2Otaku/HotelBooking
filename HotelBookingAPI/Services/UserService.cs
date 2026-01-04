using HotelBookingAPI.Models.DTO;
using AutoMapper;
using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Linq.Expressions;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO.User;

namespace Application.Services
{
    public class UserService(UserManager<User> userManager, IMapper mapper, IUnitOfWork unitOfWork)
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly UserManager<User> _userManager = userManager;
        private readonly IMapper _mapper = mapper;
        private readonly IGenericRepository<User> _userGenericRepository = unitOfWork.GetRepository<User>();
        private readonly IGenericRepository<Notification> _notificationGenericRepository = unitOfWork.GetRepository<Notification>();

		public async Task<User?> FindByLoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.Login);

            user ??= await _userManager.FindByEmailAsync(dto.Login);

            return user;
        }

        public async Task<(IEnumerable<User> Items, int TotalCount)> GetAllAsync(
            Expression<Func<User, bool>>? filter = null,
            Func<IQueryable<User>, IOrderedQueryable<User>>? orderBy = null)
        {
            return await _userGenericRepository.GetAllAsync(filter, orderBy);
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user;
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            return user;
        }

        public async Task<List<string>> GetUserRolesAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString()) ?? throw new KeyNotFoundException("User not found");
            var roles = await _userManager.GetRolesAsync(user);
            return (List<string>)roles;
        }

        public async Task<IdentityResult> Register(RegisterDto dto) 
        {
            var user = new User { UserName = dto.Username, Email = dto.Email };
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Customer");
            }

            user.LastActive = DateTime.Now;
            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        public async Task<bool> Login(LoginDto dto)
        {
            var user = await this.FindByLoginAsync(dto);

            if (user == null)
            {
                return false;
            }

            var result = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (user.EmailConfirmed == false)
            {
                return false;
            }

            user.LastActive = DateTime.Now;
            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        public async Task<UserProfileDto?> GetProfileDetails(Guid? id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
            {
                return null;
            }

            var result = _mapper.Map<UserProfileDto>(user);

            result.Notifications = await _notificationGenericRepository.GetAllWhereAsync(m => m.UserId == id);

            result.Roles = await _userManager.GetRolesAsync(user);

			return result;
        }

        public async Task<User?> FindByIdAsync(Guid userId)
        {
            return await _userManager.FindByIdAsync(userId.ToString());
        }


        public async Task<IPagedResult<User>> GetPagedAsync(
            int page = 1,
            int size = 10,
            Expression<Func<User, bool>>? filter = null,
            Func<IQueryable<User>, IOrderedQueryable<User>>? orderBy = null)
        {
            var (items, totalCount) = await _userGenericRepository.GetPagedAsync(page, size, filter, orderBy);
            return new PagedResult<User>(items, totalCount, page, size);
        }

        public async Task<int> UpdateUserAsync(UpdateUserDto userUpdateDto)
        {
            var updateUser = await _userManager.FindByIdAsync(userUpdateDto.Id.ToString());
            _mapper.Map(userUpdateDto,updateUser);          
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdateEmailConfirmAsync(UpdateEmailConfirmDto updateEmailConfirmDto)
        {
            var updateUser = await _userManager.FindByIdAsync(updateEmailConfirmDto.Id.ToString());
            _mapper.Map(updateEmailConfirmDto, updateUser);
            return await _unitOfWork.SaveChangesAsync();
        }

		public async Task<IdentityResult> UpdatePasswordAsync(UpdatePasswordDTO updatePasswordDto)
		{
			var updateUser = await _userManager.FindByIdAsync(updatePasswordDto.UserId.ToString());
            return await _userManager.ChangePasswordAsync(updateUser, updatePasswordDto.OldPassword, updatePasswordDto.NewPassword);
		}

        public async Task<ResetPasswordDto> ResetPassword(ResetPasswordDto dto)
        {
            var updateUser = await _userManager.FindByEmailAsync(dto.Email);
            var token = await _userManager.GeneratePasswordResetTokenAsync(updateUser);
            await _userManager.ResetPasswordAsync(updateUser, token, dto.NewPassword);
            return dto;
        }

        public IQueryable<UserProfileDto> GetAllUserOdata()
        {
            var (user, _) = _userGenericRepository.GetAllAsync().Result;

            var userDto = user.Select(u =>
            {
                var userDto = _mapper.Map<UserProfileDto>(u);
                return userDto;
            });

            return userDto.AsQueryable();
        }
    }
}
