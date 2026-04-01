using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public interface IVerificationService
    {
        string AddVerification(Verification verification);
        IEnumerable<Verification> GetAllVerifications();
        IEnumerable<Verification> GetOfficerTasks(int officerId);
        IEnumerable<Verification> GetByLoan(int loanId);
        Verification GetVerificationById(int id);
        string UpdateVerification(Verification verification);
        string DeleteVerification(int id);
    }
}
