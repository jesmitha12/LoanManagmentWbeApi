using System;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Models;

public partial class VwLoanSummary
{
    public int LoanRequestId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string CustomerEmail { get; set; } = null!;

    public string? AssignedOfficer { get; set; }

    public string LoanType { get; set; } = null!;

    public decimal Amount { get; set; }

    public int TenureMonths { get; set; }

    public string LoanStatus { get; set; } = null!;

    public string BgvStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
