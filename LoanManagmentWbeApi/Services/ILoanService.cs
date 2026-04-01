using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public interface ILoanService
    {
        string ApplyLoan(LoanRequest loan);
        IEnumerable<LoanRequest> GetAllLoans();
        IEnumerable<LoanRequest> GetCustomerLoans(int customerId);
        IEnumerable<LoanRequest> GetOfficerLoans(int officerId);
        string AssignOfficer(int loanId, int officerId);
        string UpdateLoanStatus(int loanId, string status, string notes);
        LoanRequest GetLoanById(int id);
    }
}
