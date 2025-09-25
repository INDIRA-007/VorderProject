using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Tenant
{
    public Guid TenantId { get; set; }

    public string TenantName { get; set; } = null!;

    public DateTime? CreatedOn { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<Store> Stores { get; set; } = new List<Store>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
