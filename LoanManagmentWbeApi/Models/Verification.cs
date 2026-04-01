using System;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Models;

public partial class Verification
{
    public int VerificationId { get; set; }

    public int LoanRequestId { get; set; }

    public int OfficerId { get; set; }

    public string VerificationType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateOnly? VisitDate { get; set; }

    public string? Notes { get; set; }

    public string? Recommendation { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual LoanRequest LoanRequest { get; set; } = null!;

    public virtual User Officer { get; set; } = null!;
}
