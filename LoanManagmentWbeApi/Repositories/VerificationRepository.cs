using LoanManagmentWbeApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace LoanManagmentWbeApi.Repositories
{
    public class VerificationRepository : IVerificationRepository
    {
        private readonly LoanManagementDbContext _context;

        public VerificationRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public void Add(Verification v)
        {
            _context.Verifications.Add(v);
        }

        public IEnumerable<Verification> GetAll()
        {
            return _context.Verifications.ToList();
        }

        public IEnumerable<Verification> GetByLoan(int loanId)
        {
            return _context.Verifications.Where(x => x.LoanRequestId == loanId).ToList();
        }

        public IEnumerable<Verification> GetByOfficer(int officerId)
        {
            return _context.Verifications.Where(x => x.OfficerId == officerId).ToList();
        }

        public Verification GetById(int id)
        {
            return _context.Verifications.Find(id);
        }

        public void Update(Verification v)
        {
            _context.Verifications.Update(v);
        }

        public void Delete(int id)
        {
            var v = _context.Verifications.Find(id);
            if (v != null)
                _context.Verifications.Remove(v);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
