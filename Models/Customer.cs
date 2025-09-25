using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Customer
{
    public Guid CustomerId { get; set; }

    public Guid UserId { get; set; }

    public Guid? MembershipId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual Membership? Membership { get; set; }

    public virtual User User { get; set; } = null!;
}
