using System.Security.Claims;
using System.Threading.Tasks;
using API.DTOs;
using API.Services;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers {

    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly TokenService _tokenService;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, TokenService tokenService)
        {
            _signInManager = signInManager;
            _tokenService = tokenService;
            _userManager = userManager;
            
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login (LoginDto loginUser) {
            // first find the user based on provided email id
            var user = await _userManager.Users.Include(p => p.Photos)
                .FirstOrDefaultAsync(x => x.Email == loginUser.Email);
            if(user == null) return Unauthorized();
            // verify the password
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginUser.Password, false);
            if(result.Succeeded) {
                var userDTO = CreateUser(user);
                return userDTO;
            }
            return Unauthorized();
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register (RegisterUserDto user) {

            // check if email already exists
            if(await _userManager.Users.AnyAsync(x => x.Email == user.Email)) {
                ModelState.AddModelError("email", "Email already taken");
                return ValidationProblem();
            }

            // check for username
            if(await _userManager.Users.AnyAsync(x => x.UserName == user.UserName)) {
                ModelState.AddModelError("userName", "Username already taken");
                return ValidationProblem();
            }

            // create the AppUser object from given data
            var appUser = new AppUser{
                DisplayName = user.DisplayName,
                Email = user.Email,
                UserName = user.UserName,
                Bio = ""                
            };

            // create user
            var result = await _userManager.CreateAsync(appUser, user.Password);
            if(result.Succeeded){
                return CreateUser(appUser);
            };

            return BadRequest("Error while registering the user");

        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<UserDto>> GetCurrentUser() {
            // get the user email from context's claims
            var Id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.Users.Include(p => p.Photos).FirstOrDefaultAsync(x => x.Id == Id);
            return CreateUser(user);
        }

        private UserDto CreateUser(AppUser user) {
            return new UserDto {
                DisplayName = user.DisplayName,
                UserName = user.UserName,
                Image = user.Photos?.FirstOrDefault(x => x.IsMain)?.Url,
                Token = _tokenService.CreateToken(user)
            };
        }

    }
}