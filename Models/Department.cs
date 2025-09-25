using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Department
{
    public Guid DepartmentId { get; set; }

    public string DepName { get; set; } = null!;

    public string DepDesc { get; set; } = null!;

    public string? ContactFname { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
