using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LoanManagmentWbeApi.Models;

public partial class FeedbackResponse
{
    public int ResponseId { get; set; }

    public int QuestionId { get; set; }

    public int CustomerId { get; set; }

    public string Answer { get; set; } = null!;

    public DateTime SubmittedAt { get; set; }
    [JsonIgnor]
    public virtual User Customer { get; set; } = null!;

    public virtual FeedbackQuestion Question { get; set; } = null!;
}
