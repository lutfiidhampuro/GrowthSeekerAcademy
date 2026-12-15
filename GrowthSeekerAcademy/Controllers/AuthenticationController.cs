using GrowthSeekerAcademy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;

namespace GrowthSeekerAcademy.Controllers
{
    [Route("")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        AppDbContext db;
        IConfiguration config;
        public AuthenticationController(AppDbContext db, IConfiguration config)
        {
            this.db = db;
            this.config = config;
        }

        private static string HashPassword(string password)
        {
            using SHA256 sha256 = SHA256.Create();
            byte[] inputbytes = Encoding.UTF8.GetBytes(password);
            byte[] hashbytes = sha256.ComputeHash(inputbytes);

            StringBuilder sb = new StringBuilder();
            foreach (byte b in hashbytes)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim();


            if (email.Any(char.IsWhiteSpace))
                return false;

            if (email.Count(x => x == '@') != 1) 
                return false;

            var parts = email.Split('@');
            string localPart = parts[0];
            string domainPart = parts[1];

            if (string.IsNullOrEmpty(localPart) || string.IsNullOrEmpty(domainPart))
                return false;

            if(!domainPart.Contains('.') || domainPart.StartsWith('.') || domainPart.EndsWith('.'))
                return false;

            return true;
        }

        private static bool IsValidPass(string password)
        {
            if(string.IsNullOrEmpty(password) || password.Length < 8) 
                return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSymbol = password.Any(x => !char.IsLetterOrDigit(x));

            return hasUpper && hasLower && hasDigit && hasSymbol;
        }
        public class createDto() 
        {
            public string Username { get; set; }
            public string Fullname { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
        }

        [HttpPost("users/register")]
        public IActionResult createRegister(createDto dto)
        {
            var query = new User();
            query.Username = dto.Username;
            query.Name = dto.Fullname;
            query.Email = dto.Email;
            query.PasswordHash = HashPassword(dto.Password);
            query.Role = "student";

            var emailExist = db.Users.Any(x => x.Email == dto.Email);
            if (emailExist)
            {
                return BadRequest(new { message = "email already exist" });
            }

            if (!IsValidEmail(dto.Email))
            {
                return UnprocessableEntity(new { message = "Validation error: email is invalid." });
            }

            if (!IsValidPass(dto.Password))
            {
                return UnprocessableEntity(new { message = "Validation error: password is invalid." });
            }

            db.Users.Add(query);
            db.SaveChanges();
            return Ok(new { message = "User registered successfully." });
        }

        string GenerateJWTToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("1234567890123456789012345678901233"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[] {
                new Claim("userId", user.Id.ToString()),
                new Claim("role", user.Role ?? "")
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public class loginDto()
        {
            public string Email { get; set; }
            public string Passsword { get; set; }
        }

        [HttpPost("users/login")]
        public IActionResult login(loginDto dto)
        {
            if (!IsValidEmail(dto.Email))
            {
                return UnprocessableEntity(new { message = "Validation error: email doesn't match format" });
            }

            if (!IsValidPass(dto.Passsword))
            {
                return UnprocessableEntity(new { message = "Validation error: password must be at least 8 characters." });
            }

            var query = db.Users.FirstOrDefault(x => x.Email == dto.Email.Trim() && x.PasswordHash == HashPassword(dto.Passsword));
            if (query == null)
            {
                return Unauthorized(new { message = "Invalid Email or Password"});
            }

            string token = GenerateJWTToken(query);

            return Ok(new { message = "Login Successful.", data = new {
                userId = query.Id,
                username = query.Username,
                role = query.Role,
                token
            } });
        }

        [Authorize]
        [HttpPost("/users/logout")]
        public IActionResult logout()
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (userId == null)
                {
                    return StatusCode(401, new { message = "Authorization token missing or invalid." });
                }
                return Ok(new { message = "Logout Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        
    }
}
