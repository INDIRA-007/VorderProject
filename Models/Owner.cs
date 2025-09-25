using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Owner
{
    public Guid OwnerId { get; set; }

    public Guid UserId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string ContactFname { get; set; } = null!;

    public string ContactLname { get; set; } = null!;

    public string ContactPosition { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[]? Logo { get; set; }

    public virtual User User { get; set; } = null!;
}
