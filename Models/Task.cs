using System;
using System.Collections.Generic;

namespace RestautAppFinal.Models;

public partial class Task
{
    public DateTime StartDate { get; set; }

    public int UserId { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Description { get; set; }

    public string State { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
