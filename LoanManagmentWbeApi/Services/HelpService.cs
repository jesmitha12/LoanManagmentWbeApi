using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace LoanManagmentWbeApi.Services
{
    public class HelpService : IHelpService
    {
        private readonly IHelpRepository _repo;

        public HelpService(IHelpRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<HelpItem> GetAllHelp()
        {
            return _repo.GetAll();
        }

        public string AddHelp(HelpItem help)
        {
            help.CreatedAt = DateTime.Now;
            help.IsActive = true;
            _repo.Add(help);
            _repo.Save();
            return "Help item added successfully";
        }

        public string UpdateHelp(HelpItem help)
        {
            var existing = _repo.GetById(help.HelpItemId);

            if (existing == null)
                return "Help item not found";

            existing.Question = help.Question;
            existing.Answer = help.Answer;
            existing.IsActive = help.IsActive;

            _repo.Update(existing);
            _repo.Save();

            return "Help item updated successfully";
        }

        public string DeleteHelp(int id)
        {
            _repo.Delete(id);
            _repo.Save();
            return "Help item deleted successfully";
        }
    }
}
