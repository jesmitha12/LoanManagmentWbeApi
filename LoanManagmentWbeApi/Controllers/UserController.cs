using LoanManagmentWbeApi.Models;
using LoanManagmentWbeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET CUSTOMERS
        [HttpGet("customers")]
        public IActionResult GetCustomers()
        {
            return Ok(_userService.GetAllCustomers());
        }

        // GET OFFICERS
        [HttpGet("officers")]
        public IActionResult GetOfficers()
        {
            return Ok(_userService.GetAllOfficers());
        }

        // UPDATE STATUS (APPROVE/REJECT)
        [HttpPut("status/{userId}")]
        public IActionResult UpdateStatus(int userId, string status)
        {
            var result = _userService.UpdateUserStatus(userId, status);
            return Ok(new { message = result });
        }

        // GET PROFILE (Common)
        [HttpGet("profile/{userId}")]
        [Authorize] // Overrides class level if simpler
        public IActionResult GetProfile(int userId)
        {
            var user = _userService.GetUserById(userId);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }
    }
}
