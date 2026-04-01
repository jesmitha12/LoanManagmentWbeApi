using LoanManagmentWbeApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace LoanManagmentWbeApi.Repositories
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly LoanManagementDbContext _context;

        public FeedbackRepository(LoanManagementDbContext context)
        {
            _context = context;
        }

        public void AddResponse(FeedbackResponse f)
        {
            _context.FeedbackResponses.Add(f);
        }

        public IEnumerable<FeedbackResponse> GetAllResponses()
        {
            return _context.FeedbackResponses.ToList();
        }

        public IEnumerable<FeedbackResponse> GetResponsesByCustomer(int customerId)
        {
            return _context.FeedbackResponses.Where(x => x.CustomerId == customerId).ToList();
        }

        public void AddQuestion(FeedbackQuestion q)
        {
            _context.FeedbackQuestions.Add(q);
        }

        public IEnumerable<FeedbackQuestion> GetAllQuestions()
        {
            return _context.FeedbackQuestions.ToList();
        }

        public FeedbackQuestion GetQuestionById(int id)
        {
            return _context.FeedbackQuestions.Find(id);
        }

        public void UpdateQuestion(FeedbackQuestion q)
        {
            _context.FeedbackQuestions.Update(q);
        }

        public void DeleteQuestion(int id)
        {
            var q = _context.FeedbackQuestions.Find(id);
            if (q != null)
                _context.FeedbackQuestions.Remove(q);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
