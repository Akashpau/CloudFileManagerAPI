using CloudFileManagerAPI.Common;
using CloudFileManagerAPI.Models;
using CloudFileManagerAPI.RequestModels;
using CloudFileManagerAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace CloudFileManagerAPI.Controllers
{
    [ApiController]
    [Route("api")]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly JwtService _jwtService;

        public LoginController(AppDbContext appDbContext, JwtService jwtService)
        {
            _appDbContext = appDbContext;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public IActionResult Register(string UserName, string Password)
        {
            var IsUserExists = _appDbContext.Usermasters.Where(x => x.UserName.ToUpper() == UserName.ToUpper());
            if (IsUserExists.Any())
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "User already exists",
                    Data = null
                });
            }
            else
            {
                Usermaster um = new Usermaster();
                um.UserName = UserName;
                um.Password = Password;
                um.IsActive = 1;

                _appDbContext.Usermasters.Add(um);
                _appDbContext.SaveChanges();

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "User created successfully",
                    Data = null
                });
            }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            var user = _appDbContext.Usermasters.Where(x => x.UserName == model.UserName && x.Password == model.Password).
                Select(x => new
                {
                    x.UserId,
                    x.UserName
                }).FirstOrDefault();

            if (User != null)
            {
                var token = _jwtService.GenerateToken(user.UserId.ToString(), user.UserName);

                return Ok(ApiResponseHelper.Success(new
                {
                    token,
                    user.UserId,
                    user.UserName
                }, "Login successful"));
            }
            else
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid username or password",
                    Data = null
                });
            }
        }
    }
}
