using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Membership
{
    public Guid MembershipId { get; set; }

    public string MembershipType { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
