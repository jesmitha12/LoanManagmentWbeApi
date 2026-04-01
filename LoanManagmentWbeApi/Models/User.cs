using System;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<FeedbackResponse> FeedbackResponses { get; set; } = new List<FeedbackResponse>();

    public virtual ICollection<LoanRequest> LoanRequestAssignedOfficers { get; set; } = new List<LoanRequest>();

    public virtual ICollection<LoanRequest> LoanRequestCustomers { get; set; } = new List<LoanRequest>();

    public virtual ICollection<Verification> Verifications { get; set; } = new List<Verification>();
}
