using System;
using System.Collections.Generic;

namespace RestautAppFinal.Models;

public partial class Stock
{
    public string Product { get; set; } = null!;

    public string? Description { get; set; }

    public byte[]? Image { get; set; }

    public int Quantity { get; set; }

    public decimal? Price { get; set; }

    public virtual ICollection<DishProduct> DishProducts { get; set; } = new List<DishProduct>();
}
