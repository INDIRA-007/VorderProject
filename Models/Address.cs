using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Address
{
    public Guid AddressId { get; set; }

    public Guid? UserId { get; set; }

    public string AddressType { get; set; } = null!;

    public string? AddressLine1 { get; set; }

    public string? City { get; set; }

    public string? Province { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public virtual User? User { get; set; }
}
