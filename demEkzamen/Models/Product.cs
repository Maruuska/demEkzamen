using System;
using System.Collections.Generic;

namespace demEkzamen.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Articul { get; set; } = null!;

    public int TypeId { get; set; }

    public string Unit { get; set; } = null!;

    public float Price { get; set; }

    public int ProviderId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public int Sale { get; set; }

    public int Count { get; set; }

    public string? Description { get; set; }

    public string? Foto { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Detail> Details { get; set; } = new List<Detail>();

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual Provider Provider { get; set; } = null!;

    public virtual Type Type { get; set; } = null!;
}
