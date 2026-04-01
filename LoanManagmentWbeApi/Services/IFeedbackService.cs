using LoanManagmentWbeApi.Models;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public interface IFeedbackService
    {
        // Responses
        string SubmitFeedback(FeedbackResponse feedback);
        IEnumerable<FeedbackResponse> GetAllFeedbacks();

        // Questions
        string AddQuestion(FeedbackQuestion q);
        IEnumerable<FeedbackQuestion> GetAllQuestions();
        string UpdateQuestion(FeedbackQuestion q);
        string DeleteQuestion(int id);
    }
}
