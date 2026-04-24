using System;
using System.Collections.Generic;

namespace RestautAppFinal.Models;

public partial class DishProduct
{
    public string DishName { get; set; } = null!;

    public string StockProduct { get; set; } = null!;

    public int QuantityUsed { get; set; }

    public virtual Dish DishNameNavigation { get; set; } = null!;

    public virtual Stock StockProductNavigation { get; set; } = null!;
}
