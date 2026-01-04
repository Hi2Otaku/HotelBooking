using Microsoft.AspNetCore.Mvc;
using Application.Services;
using System.Security.Claims;
using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Extensions;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OData.Query;
using HotelBookingAPI.Models.DTO.User;

namespace HotelBookingAPI.Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer", Policy = "CustomerPolicy")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController(UserService userService) : ControllerBase
    {
        private readonly UserService _userService = userService;

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAccountDetails(Guid? userId)
        {
            if (userId == null)
            {
                userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            }

            var result = await _userService.GetProfileDetails(userId);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("{userId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserById(Guid userId)
        {
            var user = await _userService.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            var result = await _userService.GetUserByEmail(email);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetUserByUsername(string username)
        {
            var result = await _userService.GetUserByUsername(username);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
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
            Expression<Func<User, bool>>? filter = ExpressionBuilder.BuildFilterExpression<User>(filterBy, searchTerm);
            Func<IQueryable<User>, IOrderedQueryable<User>>? orderExpression = ExpressionBuilder.BuildOrderExpression<User>(orderBy, descending);

            var result = await _userService.GetPagedAsync(page, size, filter, orderExpression);

            return Ok(result);
        }

        [HttpGet("{userId}")]
        // [Authorize(AuthenticationSchemes = "Bearer", Policy = "AdminPolicy")]
        public async Task<IActionResult> GetUserRoles(Guid userId)
        {
            List<string> roles = [];

            try
            {
                roles = await _userService.GetUserRolesAsync(userId);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }

            return Ok(roles);
        }

        [HttpPut]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateEmailConfirm([FromBody] UpdateEmailConfirmDto updateEmailConfirmDto)
        {
            try
            {
                var result = await _userService.UpdateEmailConfirmAsync(updateEmailConfirmDto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }            
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto updateUserDTO)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (currentUserId == updateUserDTO.Id.ToString()) await _userService.UpdateUserAsync(updateUserDTO);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }

            return Accepted(updateUserDTO);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordDTO updatePasswordDTO)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (currentUserId == updatePasswordDTO.UserId.ToString())
                    return new JsonResult(await _userService.UpdatePasswordAsync(updatePasswordDTO));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.GetType().Name}: {ex.Message}");
            }
            return BadRequest();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            string? filterBy = null,
            string? searchTerm = null,
            string? orderBy = null,
            bool descending = false)
        {
            Expression<Func<User, bool>>? filter = ExpressionBuilder.BuildFilterExpression<User>(filterBy, searchTerm);
            Func<IQueryable<User>, IOrderedQueryable<User>>? orderExpression = ExpressionBuilder.BuildOrderExpression<User>(orderBy, descending);

            var result = await _userService.GetAllAsync(filter, orderExpression);

            return Ok(result.Items);
        }

        [HttpGet("~/odata/User")]
        [EnableQuery]
        [AllowAnonymous]
        public async Task<IActionResult> Odata()
        {
            var query = _userService.GetAllUserOdata();
            return Ok(query);
        }
    }
}
