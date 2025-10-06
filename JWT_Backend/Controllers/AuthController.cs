using JWT_Backend.Modals;
using JWT_Backend.RepoHelpers;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Backend.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthHelper _auth;
        public AuthController(
            AuthHelper auth
        ) 
        { 
            _auth = auth;
        }
        [HttpPost("Register")]
        public IActionResult Register(RegisterModal user)
        {
            _auth.addUser(user);
            return Ok("Registered Successfully");
        }

        [HttpPost("login")]
        public IActionResult Login(LoginModal user)
        {
            return Ok("Logged in Successfully");
        }
    }
}
