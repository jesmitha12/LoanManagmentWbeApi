using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagmentWbeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _service;

        public FeedbackController(IFeedbackService service)
        {
            _service = service;
        }

        // Customer Submit Feedback
        [HttpPost("submit")]
        [Authorize(Roles = "Customer")]
        public IActionResult Submit(FeedbackResponse f)
        {
            return Ok(new { message = _service.SubmitFeedback(f) });
        }

        // Admin view all feedbacks
        [HttpGet("all-responses")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllResponses()
        {
            return Ok(_service.GetAllFeedbacks());
        }

        // Questions (Admin Management)
        [HttpPost("question")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddQuestion(FeedbackQuestion q)
        {
            return Ok(new { message = _service.AddQuestion(q) });
        }

        [HttpGet("questions")]
        public IActionResult GetAllQuestions()
        {
            return Ok(_service.GetAllQuestions());
        }

        [HttpPut("question")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateQuestion(FeedbackQuestion q)
        {
            return Ok(new { message = _service.UpdateQuestion(q) });
        }

        [HttpDelete("question/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteQuestion(int id)
        {
            return Ok(new { message = _service.DeleteQuestion(id) });
        }
    }
}
