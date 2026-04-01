using System;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Models;

public partial class VwVerificationDetail
{
    public int VerificationId { get; set; }

    public int LoanRequestId { get; set; }

    public string CustomerName { get; set; } = null!;

    public string LoanType { get; set; } = null!;

    public decimal Amount { get; set; }

    public string OfficerName { get; set; } = null!;

    public string VerificationType { get; set; } = null!;

    public string VerificationStatus { get; set; } = null!;

    public DateOnly? VisitDate { get; set; }

    public string? Recommendation { get; set; }

    public DateTime UpdatedAt { get; set; }
}
