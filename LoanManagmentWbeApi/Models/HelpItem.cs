using System;
using System.Collections.Generic;

namespace LoanManagmentWbeApi.Models;

public partial class HelpItem
{
    public int HelpItemId { get; set; }

    public string Question { get; set; } = null!;

    public string Answer { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
