using LoanManagmentWbeApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace LoanManagmentWbeApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LoanManagementDbContext _context;

        public UserRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public User GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public User GetById(int userId)
        {
            return _context.Users.Find(userId);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
        }

        public void Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
                _context.Users.Remove(user);
        }

        public IEnumerable<User> GetAllByRole(string role)
        {
            return _context.Users.Where(u => u.Role == role).ToList();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}