using System;
using System.Collections.Generic;

namespace Vorder.Models;

public partial class Order
{
    public Guid OrderId { get; set; }

    public Guid UserId { get; set; }

    public Guid StoreId { get; set; }

    public Guid ShipperId { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly RequiredDate { get; set; }

    public decimal Freight { get; set; }

    public decimal SalesTax { get; set; }

    public DateTime TimeStamp { get; set; }

    public string TransactStatus { get; set; } = null!;

    public decimal InvoiceAmount { get; set; }

    public DateOnly PaymentDate { get; set; }

    public int? ItemQuantity { get; set; }

    public Guid TenantId { get; set; }

    public Guid? ShippingAddressId { get; set; }

    public virtual ICollection<OrdersHasProduct> OrdersHasProducts { get; set; } = new List<OrdersHasProduct>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Shipper Shipper { get; set; } = null!;

    public virtual Store Store { get; set; } = null!;

    public virtual Tenant Tenant { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
