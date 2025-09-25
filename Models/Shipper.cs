using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Shipper
{
    public Guid ShipperId { get; set; }

    public string ShipperName { get; set; } = null!;

    public string? ContactName { get; set; }

    public string? Phone { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
