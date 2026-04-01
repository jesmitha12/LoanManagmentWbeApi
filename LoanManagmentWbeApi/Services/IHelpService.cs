using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public interface IHelpService
    {
        IEnumerable<HelpItem> GetAllHelp();
        string AddHelp(HelpItem help);
        string UpdateHelp(HelpItem help);
        string DeleteHelp(int id);
    }
}
