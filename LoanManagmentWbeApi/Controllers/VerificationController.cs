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
    public class VerificationController : ControllerBase
    {
        private readonly IVerificationService _service;

        public VerificationController(IVerificationService service)
        {
            _service = service;
        }

        // Admin add verification
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public IActionResult Add(Verification v)
        {
            return Ok(new { message = _service.AddVerification(v) });
        }

        // Admin view all
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllVerifications());
        }

        // Officer view assigned
        [HttpGet("officer/{id}")]
        [Authorize(Roles = "Loan Officer,Field Officer")]
        public IActionResult GetOfficerTasks(int id)
        {
            return Ok(_service.GetOfficerTasks(id));
        }

        // Officer/Admin update
        [HttpPut("update")]
        [Authorize(Roles = "Admin,Loan Officer,Field Officer")]
        public IActionResult Update(Verification v)
        {
            return Ok(new { message = _service.UpdateVerification(v) });
        }

        // Admin delete
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            return Ok(new { message = _service.DeleteVerification(id) });
        }
    }
}
