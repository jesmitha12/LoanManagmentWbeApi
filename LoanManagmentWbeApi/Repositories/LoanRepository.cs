using LoanManagmentWbeApi.Models;

namespace LoanManagmentWbeApi.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly LoanManagementDbContext _context;

        public LoanRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public void ApplyLoan(LoanRequest loan)
        {
            _context.LoanRequests.Add(loan);
        }

        public List<LoanRequest> GetAll()
        {
            return _context.LoanRequests.ToList();
        }

        public List<LoanRequest> GetByCustomer(int customerId)
        {
            return _context.LoanRequests.Where(x => x.CustomerId == customerId).ToList();
        }

        public List<LoanRequest> GetByOfficer(int officerId)
        {
            return _context.LoanRequests.Where(x => x.AssignedOfficerId == officerId).ToList();
        }

        public LoanRequest GetById(int id)
        {
            return _context.LoanRequests.Find(id);
        }

        public void Update(LoanRequest loan)
        {
            _context.LoanRequests.Update(loan);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
