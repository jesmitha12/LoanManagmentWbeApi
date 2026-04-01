using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Repositories
{
    public interface IFeedbackRepository
    {
        // Responses
        void AddResponse(FeedbackResponse f);
        IEnumerable<FeedbackResponse> GetAllResponses();
        IEnumerable<FeedbackResponse> GetResponsesByCustomer(int customerId);

        // Questions
        void AddQuestion(FeedbackQuestion q);
        IEnumerable<FeedbackQuestion> GetAllQuestions();
        FeedbackQuestion GetQuestionById(int id);
        void UpdateQuestion(FeedbackQuestion q);
        void DeleteQuestion(int id);

        void Save();
    }
}
