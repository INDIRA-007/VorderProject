using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Product
{
    public Guid ProductId { get; set; }

    public Guid StoreId { get; set; }

    public Guid DepartmentId { get; set; }

    public string Category { get; set; } = null!;

    public string Idsku { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public int? Ranking { get; set; }

    public string? ProductDesc { get; set; }

    public int? UnitsInStock { get; set; }

    public int? UnitsInOrder { get; set; }

    public byte[]? Picture { get; set; }

    public Guid TenantId { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Offer> Offers { get; set; } = new List<Offer>();

    public virtual ICollection<OrdersHasProduct> OrdersHasProducts { get; set; } = new List<OrdersHasProduct>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();

    public virtual Store Store { get; set; } = null!;

    public virtual Tenant Tenant { get; set; } = null!;

    public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
}
