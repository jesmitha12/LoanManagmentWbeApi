using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.DTOs;

namespace LoanManagmentWbeApi.Services
{
    public interface IAuthService
    {
        LoginResponseDto Login(string email, string password);
        string Register(RegisterDto dto);
        string ChangePassword(int userId, string newPassword);
    }
}
