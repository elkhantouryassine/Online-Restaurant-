using System;
using System.Collections.Generic;

namespace RestautAppFinal.Models;

public partial class Dish
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public byte[]? Image { get; set; }

    public decimal Price { get; set; }

    public bool Ispromotion { get; set; }

    public virtual ICollection<DishProduct> DishProducts { get; set; } = new List<DishProduct>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
