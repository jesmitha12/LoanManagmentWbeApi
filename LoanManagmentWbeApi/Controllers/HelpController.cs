using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagmentWbeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HelpController : ControllerBase
    {
        private readonly IHelpService _service;

        public HelpController(IHelpService service)
        {
            _service = service;
        }

        // VIEW ALL (Admin, Customer, Officer)
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllHelp());
        }

        // ADD (Admin ONLY)
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public IActionResult Add(HelpItem help)
        {
            return Ok(new { message = _service.AddHelp(help) });
        }

        // UPDATE (Admin ONLY)
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(HelpItem help)
        {
            return Ok(new { message = _service.UpdateHelp(help) });
        }

        // DELETE (Admin ONLY)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            return Ok(new { message = _service.DeleteHelp(id) });
        }
    }
}