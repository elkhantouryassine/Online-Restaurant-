using System;
using System.Collections.Generic;

namespace RestautAppFinal.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public bool Istakeaway { get; set; }

    public decimal Price { get; set; }

    public int UserId { get; set; }

    public string DishName { get; set; } = null!;

    public virtual Dish DishNameNavigation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
