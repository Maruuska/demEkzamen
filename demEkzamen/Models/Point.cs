using System;
using System.Collections.Generic;

namespace demEkzamen.Models;

public partial class Point
{
    public int Id { get; set; }

    public string Index { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string? Home { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
