using System;
using System.Collections.Generic;

namespace demEkzamen.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public int PointId { get; set; }

    public int UserId { get; set; }

    public string Code { get; set; } = null!;

    public int StatusId { get; set; }

    public virtual ICollection<Detail> Details { get; set; } = new List<Detail>();

    public virtual Point Point { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
