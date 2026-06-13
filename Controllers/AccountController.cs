using api.Dtos.Account;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace api.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<AppUser> _signinManager;

        private static string GenerateAccountNumber()
        {
            var rng = new Random();
            return string.Concat(Enumerable.Range(0, 10).Select(_ => rng.Next(0, 10).ToString()));
        }


        public AccountController(UserManager<AppUser> userManager, ITokenService tokenService, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _signinManager = signInManager;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Email!.ToLower() == loginDto.Email.ToLower());

            if (user == null) return Unauthorized(new { message = "Invalid email" });

            var result = await _signinManager.CheckPasswordSignInAsync(user, loginDto.Password!, false);

            if (!result.Succeeded) return Unauthorized(new { message = "Email not found and/or password incorrect" });

            return Ok(
                new NewUserDto
                {
                    UserId = user.Id,
                    UserName = user.UserName!,
                    Email = user.Email!,
                    WalletBalance = user.WalletBalance,
                    Token = _tokenService.CreateToken(user),
                    CreatedAt = user.CreatedAt
                }
            );
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var accountType = Enum.Parse<AccountType>(registerDto.AccountType, ignoreCase: true);
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingUser = await _userManager.FindByEmailAsync(registerDto.Email!);
                if (existingUser != null)
                    return BadRequest(new { message = "Email already in use" });

                var appUser = new AppUser
                {
                    AccountNumber = GenerateAccountNumber(),
                    Type = accountType,
                    Currency = registerDto.Currency,
                    FirstName = registerDto.Firstname!,
                    LastName = registerDto.Lastname!,
                    Address = registerDto.Address!,
                    Country = registerDto.Country!,
                    PhoneNumber = registerDto.Phone,
                    UserName = registerDto.Username,
                    DateOfBirth = registerDto.DateOfBirth,
                    Email = registerDto.Email
                };

                var createdUser = await _userManager.CreateAsync(appUser, registerDto.Password!);

                if (createdUser.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(appUser, "User");
                    if (roleResult.Succeeded)
                    {
                        return Ok(
                            new NewUserDto
                            {
                                UserId = appUser.Id,
                                UserName = appUser.UserName!,
                                Email = appUser.Email!,
                                WalletBalance = appUser.WalletBalance,
                                Token = _tokenService.CreateToken(appUser),
                                CreatedAt = appUser.CreatedAt
                            }
                        );
                    }
                    else
                    {
                        // return StatusCode(500, roleResult.Errors);
                        return StatusCode(500, new { message = "Something went wrong" });
                    }
                }
                else
                {
                    // return StatusCode(500, createdUser.Errors);
                    return StatusCode(500, new { message = "Something went wrong" });
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, new { message = e });
            }
        }


        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound("User not found.");

            return Ok(user.ToUserProfileDto());
        }
    }
}