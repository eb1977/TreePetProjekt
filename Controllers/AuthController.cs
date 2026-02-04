using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TreePetProjekt.Models;
#nullable enable

namespace TreePetProjekt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        internal const string Key = "mysupersecretkey1234567890123456";
        private const string frongLogin = "Неправильный логин или пароль";
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLogin login)
        {
            string? role = login.Username switch
            {
                "admin" when login.Password == "admin123" => "Admin",
                "user" when login.Password == "user123" => "User",
                _ => null
            };

            if (role == null)
            {
                return Unauthorized(AuthController.frongLogin);
            }

            var token = this.GenerateJwtToken(login.Username, role);
            return Ok(new { token });
        }

        private string GenerateJwtToken(string username, string role)
        {
            var key = Encoding.ASCII.GetBytes(AuthController.Key);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
