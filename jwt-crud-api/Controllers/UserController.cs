using jwt_crud_api.Models;
using jwt_crud_api.TokenProvider;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace jwt_crud_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController:ControllerBase
    {
        private UserManager<Users> _userManager;
        private SignInManager<Users> _signManager;

        public UserController(UserManager<Users> manager, SignInManager<Users> signIn)
        {
            _userManager = manager;
            _signManager = signIn;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(string email, string password)
        {
            var user = new Users
            {
                Email = email,
                UserName = email
            };
            await _userManager.CreateAsync(user, password);
            await _signManager.PasswordSignInAsync(email, password, true, false);
            return Ok($"User: {email} has been created");
        }

        [HttpPost("sign-in")]
        public async Task<IActionResult> Login(string email, string password)
        {
            await _signManager.PasswordSignInAsync(email, password, true, false);
            return Ok(TokenGenerator.GenerateToken(email));
        }
    }
}
