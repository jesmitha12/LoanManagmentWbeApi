using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Repositories
{
    public interface IVerificationRepository
    {
        void Add(Verification v);
        IEnumerable<Verification> GetAll();
        IEnumerable<Verification> GetByLoan(int loanId);
        IEnumerable<Verification> GetByOfficer(int officerId);
        Verification GetById(int id);
        void Update(Verification v);
        void Delete(int id);
        void Save();
    }
}
