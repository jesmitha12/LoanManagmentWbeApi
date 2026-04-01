using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Repositories
{
    public interface IHelpRepository
    {
        IEnumerable<HelpItem> GetAll();
        HelpItem GetById(int id);
        void Add(HelpItem help);
        void Update(HelpItem help);
        void Delete(int id);
        void Save();
    }
}
