using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Discount
{
    public Guid DiscountId { get; set; }

    public decimal DiscountPercent { get; set; }

    public virtual ICollection<Offer> Offers { get; set; } = new List<Offer>();
}
