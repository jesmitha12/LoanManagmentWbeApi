using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Repositories;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository _repo;

        public FeedbackService(IFeedbackRepository repo)
        {
            _repo = repo;
        }

        public string SubmitFeedback(FeedbackResponse feedback)
        {
            feedback.SubmittedAt = DateTime.Now;
            _repo.AddResponse(feedback);
            _repo.Save();
            return "Feedback Submitted Successfully";
        }

        public IEnumerable<FeedbackResponse> GetAllFeedbacks()
        {
            return _repo.GetAllResponses();
        }

        public string AddQuestion(FeedbackQuestion q)
        {
            q.CreatedAt = DateTime.Now;
            q.IsActive = true;
            _repo.AddQuestion(q);
            _repo.Save();
            return "Feedback Question Added Successfully";
        }

        public IEnumerable<FeedbackQuestion> GetAllQuestions()
        {
            return _repo.GetAllQuestions();
        }

        public string UpdateQuestion(FeedbackQuestion q)
        {
            var existing = _repo.GetQuestionById(q.QuestionId);
            if (existing == null) return "Question not found";

            existing.QuestionText = q.QuestionText;
            existing.IsActive = q.IsActive;

            _repo.UpdateQuestion(existing);
            _repo.Save();
            return "Feedback Question Updated Successfully";
        }

        public string DeleteQuestion(int id)
        {
            _repo.DeleteQuestion(id);
            _repo.Save();
            return "Feedback Question Deleted Successfully";
        }
    }
}
