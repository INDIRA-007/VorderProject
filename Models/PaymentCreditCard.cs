using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class PaymentCreditCard
{
    public Guid CreditCardId { get; set; }

    public Guid PaymentId { get; set; }

    public string? CardToken { get; set; }

    public string? Last4 { get; set; }

    public byte? CardExpM { get; set; }

    public short? CardExpY { get; set; }

    public string? BillingAddress { get; set; }

    public virtual Payment Payment { get; set; } = null!;
}
