using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Repositories;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public class VerificationService : IVerificationService
    {
        private readonly IVerificationRepository _repo;

        public VerificationService(IVerificationRepository repo)
        {
            _repo = repo;
        }

        public string AddVerification(Verification v)
        {
            v.Status = "Pending";
            v.UpdatedAt = DateTime.Now;
            _repo.Add(v);
            _repo.Save();
            return "Verification Task Created Successfully";
        }

        public IEnumerable<Verification> GetAllVerifications()
        {
            return _repo.GetAll();
        }

        public IEnumerable<Verification> GetByLoan(int loanId)
        {
            return _repo.GetByLoan(loanId);
        }

        public IEnumerable<Verification> GetOfficerTasks(int officerId)
        {
            return _repo.GetByOfficer(officerId);
        }

        public Verification GetVerificationById(int id)
        {
            return _repo.GetById(id);
        }

        public string UpdateVerification(Verification v)
        {
            var existing = _repo.GetById(v.VerificationId);
            if (existing == null) return "Verification task not found";

            existing.Status = v.Status;
            existing.Recommendation = v.Recommendation;
            existing.Notes = v.Notes;
            existing.UpdatedAt = DateTime.Now;

            _repo.Update(existing);
            _repo.Save();
            return "Verification Updated Successfully";
        }

        public string DeleteVerification(int id)
        {
            _repo.Delete(id);
            _repo.Save();
            return "Verification Task Deleted Successfully";
        }
    }
}
