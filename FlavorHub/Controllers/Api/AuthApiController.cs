using FlavorHub.Dtos;
using FlavorHub.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FlavorHub.Controllers.Api
{
    // POST /api/auth/login: a program swaps an email and password for a token.
    // The Log in PAGE gives a browser a cookie; this gives a program a token.
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _users;
        private readonly IConfiguration _config;

        public AuthApiController(UserManager<IdentityUser> users, IConfiguration config)
        {
            _users = users;
            _config = config;
        }

        // [AllowAnonymous]: nobody has a token yet when they ask for one.
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto input)
        {
            // 1. Is there such a user, and is the password right? If not: 401.
            //    The same answer for both, so a stranger can't find out which emails exist.
            IdentityUser? user = await _users.FindByEmailAsync(input.Email);
            if (user == null)
            {
                return Unauthorized(new { message = "Wrong email or password" });
            }
            bool password_ok = await _users.CheckPasswordAsync(user, input.Password);
            if (!password_ok)
            {
                return Unauthorized(new { message = "Wrong email or password" });
            }

            // 2. Claims: what the token says about this user. Who they are, and their roles.
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim("sub", user.Id));
            claims.Add(new Claim("email", input.Email));
            IList<string> roles = await _users.GetRolesAsync(user);
            foreach (string role in roles)
            {
                claims.Add(new Claim("role", role));
            }

            // 3. Sign it with the key in appsettings.json.
            string key_text = _config["Jwt:Key"]!;
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key_text));
            SigningCredentials signing = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            DateTime expires = DateTime.UtcNow.AddMinutes(60);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: signing);

            // 4. Turn it into the text that goes in the Authorization header. 200 OK.
            string token_text = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new LoginResponseDto(token_text, expires, input.Email, roles));
        }
    }
}