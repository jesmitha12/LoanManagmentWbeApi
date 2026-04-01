using System;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Models;

public partial class LoanRequest
{
    public int LoanRequestId { get; set; }

    public int CustomerId { get; set; }

    public int? AssignedOfficerId { get; set; }

    public string LoanType { get; set; } = null!;

    public decimal Amount { get; set; }

    public int TenureMonths { get; set; }

    public decimal MonthlyIncome { get; set; }

    public string EmploymentType { get; set; } = null!;

    public string? Purpose { get; set; }

    public string? Notes { get; set; }

    public string Status { get; set; } = null!;

    public string BgvStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User? AssignedOfficer { get; set; }

    public virtual User Customer { get; set; } = null!;

    public virtual ICollection<Verification> Verifications { get; set; } = new List<Verification>();
}
