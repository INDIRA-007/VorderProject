using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Vorder.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Discount> Discounts { get; set; }

    public virtual DbSet<Membership> Memberships { get; set; }

    public virtual DbSet<Offer> Offers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrdersHasProduct> OrdersHasProducts { get; set; }

    public virtual DbSet<Owner> Owners { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentCreditCard> PaymentCreditCards { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Shipper> Shippers { get; set; }

    public virtual DbSet<ShoppingCart> ShoppingCarts { get; set; }

    public virtual DbSet<Store> Stores { get; set; }

    public virtual DbSet<Tenant> Tenants { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Wishlist> Wishlists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-KU2HBIM;Database=VORDER;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("PK__Address__091C2A1B988CD0AF");

            entity.ToTable("Address");

            entity.HasIndex(e => e.UserId, "IX_Address_UserID");

            entity.Property(e => e.AddressId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("AddressID");
            entity.Property(e => e.AddressLine1).HasMaxLength(100);
            entity.Property(e => e.AddressType).HasMaxLength(20);
            entity.Property(e => e.City).HasMaxLength(45);
            entity.Property(e => e.Country).HasMaxLength(45);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Province).HasMaxLength(45);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Address__UserID__17F790F9");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64B8BCD3E0A1");

            entity.HasIndex(e => e.Email, "IX_Customers_Email").IsUnique();

            entity.HasIndex(e => e.UserId, "IX_Customers_UserID");

            entity.HasIndex(e => e.UserId, "UQ__Customer__1788CCAD706BC9A9").IsUnique();

            entity.Property(e => e.CustomerId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("CustomerID");
            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.FirstName).HasMaxLength(45);
            entity.Property(e => e.LastName).HasMaxLength(45);
            entity.Property(e => e.MembershipId).HasColumnName("MembershipID");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Membership).WithMany(p => p.Customers)
                .HasForeignKey(d => d.MembershipId)
                .HasConstraintName("FK__Customers__Membe__48CFD27E");

            entity.HasOne(d => d.User).WithOne(p => p.Customer)
                .HasForeignKey<Customer>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Customers__UserI__47DBAE45");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BCD7E214F8B");

            entity.ToTable("Department");

            entity.Property(e => e.DepartmentId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("DepartmentID");
            entity.Property(e => e.ContactFname).HasMaxLength(50);
            entity.Property(e => e.DepDesc).HasMaxLength(225);
            entity.Property(e => e.DepName).HasMaxLength(45);
        });

        modelBuilder.Entity<Discount>(entity =>
        {
            entity.HasKey(e => e.DiscountId).HasName("PK__Discount__E43F6DF60B6A2C02");

            entity.ToTable("Discount");

            entity.Property(e => e.DiscountId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("DiscountID");
            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.HasKey(e => e.MembershipId).HasName("PK__Membersh__92A78599A1FE9F87");

            entity.ToTable("Membership");

            entity.Property(e => e.MembershipId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("MembershipID");
            entity.Property(e => e.MembershipType).HasMaxLength(45);
        });

        modelBuilder.Entity<Offer>(entity =>
        {
            entity.HasKey(e => e.OfferId).HasName("PK__Offer__8EBCF0B19966F3E4");

            entity.ToTable("Offer");

            entity.Property(e => e.OfferId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("OfferID");
            entity.Property(e => e.DiscountId).HasColumnName("DiscountID");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");

            entity.HasOne(d => d.Discount).WithMany(p => p.Offers)
                .HasForeignKey(d => d.DiscountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Offer__DiscountI__6D0D32F4");

            entity.HasOne(d => d.Product).WithMany(p => p.Offers)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Offer__ProductID__6C190EBB");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BAFEBE8449E");

            entity.HasIndex(e => e.OrderDate, "IX_Orders_OrderDate");

            entity.HasIndex(e => e.StoreId, "IX_Orders_StoreID");

            entity.HasIndex(e => e.UserId, "IX_Orders_UserID");

            entity.Property(e => e.OrderId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("OrderID");
            entity.Property(e => e.Freight).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.InvoiceAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.SalesTax).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ShipperId).HasColumnName("ShipperID");
            entity.Property(e => e.ShippingAddressId).HasColumnName("ShippingAddressID");
            entity.Property(e => e.StoreId).HasColumnName("StoreID");
            entity.Property(e => e.TenantId).HasColumnName("TenantID");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TransactStatus)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Shipper).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ShipperId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__ShipperI__05D8E0BE");

            entity.HasOne(d => d.Store).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Store");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Orders)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__TenantID__06CD04F7");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__UserID__03F0984C");
        });

        modelBuilder.Entity<OrdersHasProduct>(entity =>
        {
            entity.HasKey(e => e.OrderProductId).HasName("PK__Orders_h__29B019E222E9CDC4");

            entity.ToTable("Orders_has_Product");

            entity.HasIndex(e => e.OrderId, "IX_Orders_has_Product_OrderID");

            entity.Property(e => e.OrderProductId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("OrderProductID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.OrdersHasProducts)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders_ha__Order__0A9D95DB");

            entity.HasOne(d => d.Product).WithMany(p => p.OrdersHasProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders_ha__Produ__0B91BA14");
        });

        modelBuilder.Entity<Owner>(entity =>
        {
            entity.HasKey(e => e.OwnerId).HasName("PK__Owners__81938598D1C9150D");

            entity.HasIndex(e => e.Email, "IX_Owners_Email").IsUnique();

            entity.HasIndex(e => e.UserId, "UQ__Owners__1788CCADBE101D72").IsUnique();

            entity.Property(e => e.OwnerId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("OwnerID");
            entity.Property(e => e.CompanyName).HasMaxLength(50);
            entity.Property(e => e.ContactFname)
                .HasMaxLength(50)
                .HasColumnName("ContactFName");
            entity.Property(e => e.ContactLname)
                .HasMaxLength(50)
                .HasColumnName("ContactLName");
            entity.Property(e => e.ContactPosition).HasMaxLength(50);
            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("xxx-xxx-xxxx");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.Owner)
                .HasForeignKey<Owner>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Owners__UserID__4E88ABD4");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A58C18EF8BE");

            entity.ToTable("Payment");

            entity.HasIndex(e => e.OrderId, "IX_Payment_OrderID");

            entity.Property(e => e.PaymentId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("PaymentID");
            entity.Property(e => e.Amount).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);

            entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payment__Created__10566F31");
        });

        modelBuilder.Entity<PaymentCreditCard>(entity =>
        {
            entity.HasKey(e => e.CreditCardId).HasName("PK__Payment___6EB1F5103AB42AD8");

            entity.ToTable("Payment_CreditCard");

            entity.HasIndex(e => e.PaymentId, "IX_Payment_CreditCard_PaymentID");

            entity.Property(e => e.CreditCardId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("CreditCardID");
            entity.Property(e => e.BillingAddress).HasMaxLength(200);
            entity.Property(e => e.CardToken)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Last4)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");

            entity.HasOne(d => d.Payment).WithMany(p => p.PaymentCreditCards)
                .HasForeignKey(d => d.PaymentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payment_C__Payme__14270015");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Product__B40CC6EDB5C09592");

            entity.ToTable("Product");

            entity.HasIndex(e => e.ProductName, "IX_Product_Name");

            entity.HasIndex(e => e.StoreId, "IX_Product_StoreID");

            entity.HasIndex(e => e.TenantId, "IX_Product_TenantID");

            entity.Property(e => e.ProductId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("ProductID");
            entity.Property(e => e.Category).HasMaxLength(45);
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Idsku)
                .HasMaxLength(20)
                .HasColumnName("IDSKU");
            entity.Property(e => e.ProductName).HasMaxLength(200);
            entity.Property(e => e.StoreId).HasColumnName("StoreID");
            entity.Property(e => e.TenantId).HasColumnName("TenantID");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Department).WithMany(p => p.Products)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Product__Departm__5CD6CB2B");

            entity.HasOne(d => d.Store).WithMany(p => p.Products)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Store");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Products)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Product__TenantI__5EBF139D");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Reviews__74BC79AE69D29C4A");

            entity.HasIndex(e => e.ProductId, "IX_Reviews_ProductID");

            entity.HasIndex(e => e.UserId, "IX_Reviews_UserID");

            entity.Property(e => e.ReviewId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("ReviewID");
            entity.Property(e => e.CustomerReview).HasMaxLength(255);
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Product).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reviews__Product__6383C8BA");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reviews__UserID__6477ECF3");
        });

        modelBuilder.Entity<Shipper>(entity =>
        {
            entity.HasKey(e => e.ShipperId).HasName("PK__Shipper__1F8AFFB91E78EE4A");

            entity.ToTable("Shipper");

            entity.Property(e => e.ShipperId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("ShipperID");
            entity.Property(e => e.ContactName).HasMaxLength(45);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ShipperName).HasMaxLength(45);
        });

        modelBuilder.Entity<ShoppingCart>(entity =>
        {
            entity.HasKey(e => e.CartId).HasName("PK__Shopping__51BCD79739E1EA0C");

            entity.ToTable("ShoppingCart");

            entity.HasIndex(e => e.ProductId, "IX_ShoppingCart_ProductID");

            entity.HasIndex(e => e.UserId, "IX_ShoppingCart_UserID");

            entity.Property(e => e.CartId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("CartID");
            entity.Property(e => e.OrderStatus)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Product).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ShoppingC__Produ__72C60C4A");

            entity.HasOne(d => d.User).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ShoppingC__UserI__71D1E811");
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.HasKey(e => e.StoreId).HasName("PK__Stores__3B82F0E1331E1528");

            entity.HasIndex(e => e.OwnerId, "IX_Stores_OwnerID");

            entity.HasIndex(e => e.TenantId, "IX_Stores_TenantID");

            entity.Property(e => e.StoreId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("StoreID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.OwnerId).HasColumnName("OwnerID");
            entity.Property(e => e.StoreName).HasMaxLength(100);
            entity.Property(e => e.TenantId).HasColumnName("TenantID");
            entity.Property(e => e.Theme).HasMaxLength(100);

            entity.HasOne(d => d.Owner).WithMany(p => p.Stores)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Stores__OwnerID__5535A963");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Stores)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Stores__TenantID__5629CD9C");
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(e => e.TenantId).HasName("PK__Tenants__2E9B4781E185AE09");

            entity.Property(e => e.TenantId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("TenantID");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TenantName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC668E2C90");

            entity.HasIndex(e => e.Role, "IX_Users_Role");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105343CD8674C").IsUnique();

            entity.HasIndex(e => e.Email, "UX_Users_Email").IsUnique();

            entity.Property(e => e.UserId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("UserID");
            entity.Property(e => e.DateCreated).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FirstName).HasMaxLength(45);
            entity.Property(e => e.LastName).HasMaxLength(45);
            entity.Property(e => e.Password).HasMaxLength(512);
            entity.Property(e => e.Role)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TenantId).HasColumnName("TenantID");

            entity.HasOne(d => d.Tenant).WithMany(p => p.Users)
                .HasForeignKey(d => d.TenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__TenantID__403A8C7D");
        });

        modelBuilder.Entity<Wishlist>(entity =>
        {
            entity.HasKey(e => e.WishlistId).HasName("PK__Wishlist__233189CBCFAA2930");

            entity.ToTable("Wishlist");

            entity.HasIndex(e => e.UserId, "IX_Wishlist_UserID");

            entity.Property(e => e.WishlistId)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("WishlistID");
            entity.Property(e => e.DateAdded)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Product).WithMany(p => p.Wishlists)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Wishlist__Produc__787EE5A0");

            entity.HasOne(d => d.User).WithMany(p => p.Wishlists)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Wishlist__UserID__778AC167");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
