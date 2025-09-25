using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Store
{
    public Guid StoreId { get; set; }

    public string StoreName { get; set; } = null!;

    public Guid OwnerId { get; set; }

    public string? Theme { get; set; }

    public bool IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid TenantId { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User Owner { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual Tenant Tenant { get; set; } = null!;
}
