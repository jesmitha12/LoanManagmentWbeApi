using LoanManagmentWbeApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace LoanManagmentWbeApi.Repositories
{
    public class HelpRepository : IHelpRepository
    {
        private readonly LoanManagementDbContext _context;

        public HelpRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public IEnumerable<HelpItem> GetAll()
        {
            return _context.HelpItems.ToList();
        }

        public HelpItem GetById(int id)
        {
            return _context.HelpItems.Find(id);
        }

        public void Add(HelpItem help)
        {
            _context.HelpItems.Add(help);
        }

        public void Update(HelpItem help)
        {
            _context.HelpItems.Update(help);
        }

        public void Delete(int id)
        {
            var item = _context.HelpItems.Find(id);
            if (item != null)
                _context.HelpItems.Remove(item);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
