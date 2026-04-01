using System;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Models;

public partial class FeedbackQuestion
{
    public int QuestionId { get; set; }

    public string QuestionText { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<FeedbackResponse> FeedbackResponses { get; set; } = new List<FeedbackResponse>();
}
