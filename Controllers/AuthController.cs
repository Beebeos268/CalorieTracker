using Asp.Versioning;
using CalorieTracker.DTOs; 
using CalorieTracker.Models; 
using CalorieTracker.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;

namespace CalorieTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1.0")] 
    [ApiVersion("2.0")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        [HttpPost("register")]   
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = new AppUser
            {
                UserName = registerDto.Username,
                Email = registerDto.Email
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password!);

            if (result.Succeeded)
            {
                return Ok(new { Message = "User registered successfully!" });
            }
            else
            {
                return BadRequest(result.Errors);
            }
        }


        [HttpPost("login")]          
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByNameAsync(loginDto.Username!);
            if (user == null)
            {
                return Unauthorized(new { Message = "Invalid username or password" } );
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password!, false);

            if (result.Succeeded)
            {
                var token = _tokenService.CreateToken(user);

                return Ok(new
                {
                    Username = user.UserName,
                    Email = user.Email,
                    Token = token 
                });
             
            }
            else
            {
                return Unauthorized(new { Message = "Invalid username or password" });
            }
        }
    }
}