using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Repositories;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public IEnumerable<User> GetAllCustomers()
        {
            return _userRepo.GetAllByRole("Customer");
        }

        public IEnumerable<User> GetAllOfficers()
        {
            var officers = _userRepo.GetAllByRole("Loan Officer").ToList();
            officers.AddRange(_userRepo.GetAllByRole("Field Officer"));
            return officers;
        }

        public User GetUserById(int userId)
        {
            return _userRepo.GetById(userId);
        }

        public string UpdateUserStatus(int userId, string status)
        {
            var user = _userRepo.GetById(userId);
            if (user == null)
                return "User not found";

            user.Status = status;
            _userRepo.Update(user);
            _userRepo.Save();

            return $"User status updated to {status}";
        }
    }
}
