using LoanManagmentWbeApi.Models;

namespace LoanManagmentWbeApi.Repositories
{
    public interface ILoanRepository
    {
        void ApplyLoan(LoanRequest loan);
        List<LoanRequest> GetAll();
        List<LoanRequest> GetByCustomer(int customerId);
        List<LoanRequest> GetByOfficer(int officerId);
        LoanRequest GetById(int id);
        void Update(LoanRequest loan);
        void Save();
    }
}
