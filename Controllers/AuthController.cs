using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WebNetCore.Helper;
using WebNetCore.Models;

namespace WebNetCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ContextProduct _context;
        private readonly IConfiguration _config;
        readonly PasswordHasher hasher = new PasswordHasher();

        public AuthController(ContextProduct context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        [Route("login", Name = "login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            if (ModelState.IsValid)
            {
                var isValidUser = await IsValidUser(user.Username, user.Password);

                if (isValidUser)
                {
                    var token = JwtTokenGenerator.GenerateJwtToken(user, _config);
                    return Ok(new { token, success = true, redirectUrl = Url.Link("Default", new { Controller = "Home", Action = "Index" }) });
                }
                else
                {
                    return BadRequest("Login failed. Invalid username or password.");
                }
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("registration", Name = "registration")]
        public async Task<IActionResult> Registration([FromBody] User user)
        {
            if (await IsUsernameTakenAsync(user.Username))
            {
                return BadRequest("Username sudah dipakai");
            }

            var passwordHash = hasher.HashPassword(user.Password);

            var newUser = new User
            {
                Username = user.Username,
                Password = passwordHash,
                Name = user.Name,
                Gender = user.Gender
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return CreatedAtRoute("registration", new { id = user.UserID }, user);
        }

        private async Task<bool> IsValidUser(string username, string password)
        {
            using (_context)
            {
                var user = await _context.Users.SingleOrDefaultAsync(u => u.Username == username);

                if (user != null)
                {
                    if (hasher.HashPassword(password) == user.Password)
                    {
                        return true;
                    }
                }
                else 
                {
                    return false;
                }
                return false;
            }
        }

        [HttpPost]
        [Route("logout")]
        public IActionResult Logout([FromServices] IBlacklistTokenService blacklistToken)
        {
            var text = "Logged Out Successfully";
            var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            blacklistToken.AddTokenToBlacklist(token);
            return Ok(new { text, success = true, redirectUrl = Url.Link("Default", new { Controller = "Home", Action = "Login" }) });
        }

        public async Task<bool> IsUsernameTakenAsync(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username);
        }
    }
}
