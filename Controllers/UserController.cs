using Microsoft.AspNetCore.Mvc;
using PropertyBusiness.Dtos;
using PropertyBusiness.Services;

namespace PropertyBusiness.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = await _userService.RegisterAsync(dto.Email);

            return Ok(user);
        }
        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail(VerifyEmailDto dto)
        {
            var result =await _userService.VerifyEmailAsync(dto.UserId,dto.VerifyCode);

            if (!result)
                return BadRequest("Invalid or expired verification code.");
            return Ok("Email verified successfully.");
        }
        [HttpPost("select-user-type")]
        public async Task<IActionResult> SelectUserType(SelectUserTypeDto dto)
        {
            var result = await _userService.SelectUserTypeAsync(dto.UserId, dto.Type);

            return Ok(result);
        }   
        
    }
}