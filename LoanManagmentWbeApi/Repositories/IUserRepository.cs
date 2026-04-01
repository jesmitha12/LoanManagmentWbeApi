using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Repositories
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        User GetById(int userId);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
        IEnumerable<User> GetAllByRole(string role);
        void Save();
    }
}
