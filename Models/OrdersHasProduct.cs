using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class OrdersHasProduct
{
    public Guid OrderProductId { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
