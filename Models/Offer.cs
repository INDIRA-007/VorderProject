using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Offer
{
    public Guid OfferId { get; set; }

    public Guid ProductId { get; set; }

    public Guid DiscountId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual Discount Discount { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
