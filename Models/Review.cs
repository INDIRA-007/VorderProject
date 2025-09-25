using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Review
{
    public Guid ReviewId { get; set; }

    public Guid ProductId { get; set; }

    public Guid UserId { get; set; }

    public string? CustomerReview { get; set; }

    public byte Rating { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
