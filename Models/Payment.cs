using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Payment
{
    public Guid PaymentId { get; set; }

    public Guid OrderId { get; set; }

    public decimal? Amount { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<PaymentCreditCard> PaymentCreditCards { get; set; } = new List<PaymentCreditCard>();
}
