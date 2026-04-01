using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Repositories;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _repo;

        public LoanService(ILoanRepository repo)
        {
            _repo = repo;
        }

        public string ApplyLoan(LoanRequest loan)
        {
            loan.Status = "Pending";
            loan.CreatedAt = DateTime.Now;
            _repo.ApplyLoan(loan);
            _repo.Save();
            return "Loan Applied Successfully";
        }

        public IEnumerable<LoanRequest> GetAllLoans()
        {
            return _repo.GetAll();
        }

        public IEnumerable<LoanRequest> GetCustomerLoans(int customerId)
        {
            return _repo.GetByCustomer(customerId);
        }

        public IEnumerable<LoanRequest> GetOfficerLoans(int officerId)
        {
            return _repo.GetByOfficer(officerId);
        }

        public string AssignOfficer(int loanId, int officerId)
        {
            var loan = _repo.GetById(loanId);
            if (loan == null) return "Loan not found";

            loan.AssignedOfficerId = officerId;
            loan.BgvStatus = "In Progress";

            _repo.Update(loan);
            _repo.Save();

            return "Officer Assigned Successfully";
        }

        public string UpdateLoanStatus(int loanId, string status, string notes)
        {
            var loan = _repo.GetById(loanId);
            if (loan == null) return "Loan not found";

            loan.Status = status;
            if (!string.IsNullOrEmpty(notes))
            {
                loan.Notes = notes;
            }

            _repo.Update(loan);
            _repo.Save();

            return "Loan Status Updated Successfully";
        }

        public LoanRequest GetLoanById(int id)
        {
            return _repo.GetById(id);
        }
    }
}
