using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAllCustomers();
        IEnumerable<User> GetAllOfficers();
        string UpdateUserStatus(int userId, string status);
        User GetUserById(int userId);
    }
}
