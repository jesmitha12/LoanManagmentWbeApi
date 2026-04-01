using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Repositories;
using LoanManagmentWbeApi.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LoanManagmentWbeApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        public LoginResponseDto Login(string email, string password)
        {
            var user = _userRepo.GetByEmail(email);

            if (user == null || user.PasswordHash != password)
                return null;

            if (user.Status != "Approved" && user.Role != "Admin")
                throw new Exception("Account is not approved yet.");

            var token = GenerateJwtToken(user);

            return new LoginResponseDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }

        public string Register(RegisterDto dto)
        {
            if (_userRepo.GetByEmail(dto.Email) != null)
                return "Email already exists";

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = dto.Password,
                Role = dto.Role ?? "Customer",
                Status = (dto.Role == "Admin") ? "Approved" : "Pending",
                CreatedAt = DateTime.Now
            };

            _userRepo.Add(user);
            _userRepo.Save();

            return "Registration successful. Please wait for Admin approval.";
        }

        public string ChangePassword(int userId, string newPassword)
        {
            var user = _userRepo.GetById(userId);

            if (user == null)
                return "User not found";

            user.PasswordHash = newPassword; 

            _userRepo.Update(user);
            _userRepo.Save();

            return "Password updated successfully";
        }

        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("Name", user.Name)
            };

            var token = new JwtSecurityToken(_config["Jwt:Issuer"],
              _config["Jwt:Issuer"],
              claims,
              expires: DateTime.Now.AddMinutes(120),
              signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
