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
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _service;

        public LoanController(ILoanService service)
        {
            _service = service;
        }

        // Customer Apply Loan
        [HttpPost("apply")]
        [Authorize(Roles = "Customer")]
        public IActionResult ApplyLoan(LoanRequest loan)
        {
            return Ok(new { message = _service.ApplyLoan(loan) });
        }

        // Admin View All
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllLoans());
        }

        // Customer View Own Loans
        [HttpGet("customer/{id}")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetCustomerLoans(int id)
        {
            return Ok(_service.GetCustomerLoans(id));
        }

        // Officer View Assigned Loans
        [HttpGet("officer/{id}")]
        [Authorize(Roles = "Loan Officer,Field Officer")]
        public IActionResult GetOfficerLoans(int id)
        {
            return Ok(_service.GetOfficerLoans(id));
        }

        // Admin Assign Officer
        [HttpPost("assign")]
        [Authorize(Roles = "Admin")]
        public IActionResult AssignOfficer(int loanId, int officerId)
        {
            return Ok(new { message = _service.AssignOfficer(loanId, officerId) });
        }

        // Admin Update Status (Approve/Reject)
        [HttpPut("status/{loanId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateStatus(int loanId, string status, string notes)
        {
            return Ok(new { message = _service.UpdateLoanStatus(loanId, status, notes) });
        }
    }
}
