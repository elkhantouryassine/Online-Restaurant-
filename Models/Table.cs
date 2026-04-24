using System;
using System.Collections.Generic;

namespace RestautAppFinal.Models;

public partial class Table
{
    public int TableNum { get; set; }

    public bool Isavailable { get; set; }

    public int? UserId { get; set; }

    public virtual User User { get; set; }
}
