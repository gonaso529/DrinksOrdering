using DrinksOrdering.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DrinksOrdering.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductOptionGroup> ProductOptionGroups => Set<ProductOptionGroup>();
    public DbSet<ProductOption> ProductOptions => Set<ProductOption>();
    public DbSet<CustomerSession> CustomerSessions => Set<CustomerSession>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OrderDetailOption> OrderDetailOptions => Set<OrderDetailOption>();
    public DbSet<Establishment> Establishments => Set<Establishment>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Tab> Tabs => Set<Tab>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =====================================
        // SECUENCIA DE NUMERACION DE ORDENES
        // =====================================

        modelBuilder.HasSequence<int>("OrderNumberSequence")
            .StartsAt(1)
            .IncrementsBy(1);

        modelBuilder.Entity<Order>()
            .Property(o => o.OrderNumber)
            .HasDefaultValueSql("NEXT VALUE FOR [OrderNumberSequence]");

        // =====================================
        // LIMITES DE TEXTO
        // =====================================

        modelBuilder.Entity<Category>()
            .Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Product>()
            .Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<Product>()
            .Property(x => x.Description)
            .HasMaxLength(500);

        modelBuilder.Entity<Product>()
            .Property(x => x.ImageUrl)
            .HasMaxLength(2048);

        modelBuilder.Entity<ProductOptionGroup>()
            .Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<ProductOption>()
            .Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<OrderDetail>()
            .Property(x => x.ProductName)
            .HasMaxLength(150)
            .IsRequired();

        modelBuilder.Entity<OrderDetailOption>()
            .Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        // =====================================
        // PRECISION DE IMPORTES
        // =====================================

        modelBuilder.Entity<Product>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ProductOption>()
            .Property(x => x.ExtraPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderDetail>()
            .Property(x => x.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderDetail>()
            .Property(x => x.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderDetail>()
            .Property(x => x.LineTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderDetailOption>()
            .Property(x => x.ExtraPrice)
            .HasPrecision(18, 2);

        // =====================================
        // INDICES UNICOS
        // =====================================

        modelBuilder.Entity<CustomerSession>()
            .HasIndex(x => x.Token)
            .IsUnique();

        modelBuilder.Entity<Order>()
            .HasIndex(x => x.OrderNumber)
            .IsUnique();

        modelBuilder.Entity<Order>()
            .HasIndex(x => x.PublicId)
            .IsUnique();

        modelBuilder.Entity<Order>()
            .HasIndex(x => new { x.CustomerSessionId, x.ClientRequestId })
            .IsUnique();

        // =====================================
        // RELACIONES Y BORRADO EN CASCADA
        // =====================================

        // Category -> Products
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        // Product -> ProductOptionGroups
        modelBuilder.Entity<ProductOptionGroup>()
            .HasOne(g => g.Product)
            .WithMany(p => p.OptionGroups)
            .HasForeignKey(g => g.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // ProductOptionGroup -> ProductOptions
        modelBuilder.Entity<ProductOption>()
            .HasOne(o => o.Group)
            .WithMany(g => g.Options)
            .HasForeignKey(o => o.ProductOptionGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        // CustomerSession -> Orders
        // Se conserva el historial de órdenes.
        modelBuilder.Entity<Order>()
            .HasOne(o => o.CustomerSession)
            .WithMany(s => s.Orders)
            .HasForeignKey(o => o.CustomerSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order -> OrderDetails
        modelBuilder.Entity<OrderDetail>()
            .HasOne(d => d.Order)
            .WithMany(o => o.Details)
            .HasForeignKey(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // OrderDetail -> OrderDetailOptions
        modelBuilder.Entity<OrderDetailOption>()
            .HasOne(o => o.OrderDetail)
            .WithMany(d => d.Options)
            .HasForeignKey(o => o.OrderDetailId)
            .OnDelete(DeleteBehavior.Cascade);

        // Product -> OrderDetails
        // No se permite borrar productos utilizados en órdenes.
        modelBuilder.Entity<OrderDetail>()
            .HasOne(d => d.Product)
            .WithMany()
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // =====================================
        // CHECK CONSTRAINTS
        // =====================================

        modelBuilder.Entity<Product>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Products_Price",
                "[Price] >= 0"));

        modelBuilder.Entity<ProductOption>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_ProductOptions_ExtraPrice",
                "[ExtraPrice] >= 0"));

        modelBuilder.Entity<ProductOptionGroup>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_ProductOptionGroups_MinSelections",
                    "[MinSelections] >= 0");

                t.HasCheckConstraint(
                    "CK_ProductOptionGroups_MaxSelections",
                    "[MaxSelections] >= [MinSelections]");
            });

        modelBuilder.Entity<Order>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Orders_Total",
                "[Total] >= 0"));

        modelBuilder.Entity<OrderDetail>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_OrderDetails_Quantity",
                    "[Quantity] > 0");

                t.HasCheckConstraint(
                    "CK_OrderDetails_UnitPrice",
                    "[UnitPrice] >= 0");

                t.HasCheckConstraint(
                    "CK_OrderDetails_Subtotal",
                    "[Subtotal] >= 0");

                t.HasCheckConstraint(
                    "CK_OrderDetails_LineTotal",
                    "[LineTotal] >= 0");
            });

        modelBuilder.Entity<OrderDetailOption>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_OrderDetailOptions_ExtraPrice",
                "[ExtraPrice] >= 0"));

        // =====================================
        // INDICES PARA CONSULTAS Y PAGINACION
        // =====================================

        // Listado general de órdenes por fecha.
        modelBuilder.Entity<Order>()
            .HasIndex(x => x.CreatedAtUtc);

        // Filtros por estado y fecha.
        modelBuilder.Entity<Order>()
            .HasIndex(x => new { x.OrderStatus, x.CreatedAtUtc });

        modelBuilder.Entity<Order>()
            .HasIndex(x => new { x.PaymentStatus, x.CreatedAtUtc });

        // Los índices de claves foráneas (CategoryId,
        // ProductId, OrderId, etc.) son generados
        // automáticamente por EF Core cuando corresponde.

        // =====================================
        // CONFIGURACION DE FECHAS UTC
        // =====================================

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(UtcDateTimeConverter);
                }
            }
        }

        // =====================================
        // USERS
        // =====================================

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(x => x.Username)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.NormalizedUsername)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.FullName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Role)
                .HasConversion<int>();

            // Un nombre de usuario puede repetirse
            // en establecimientos diferentes.
            entity.HasIndex(x => new
            {
                x.EstablishmentId,
                x.NormalizedUsername
            }).IsUnique();
        });

        // Establishment -> Users
            modelBuilder.Entity<User>()
                .HasOne(x => x.Establishment)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.EstablishmentId)
                .OnDelete(DeleteBehavior.Restrict);

        // Establishment -> Categories
        modelBuilder.Entity<Category>()
            .HasOne(x => x.Establishment)
            .WithMany(x => x.Categories)
            .HasForeignKey(x => x.EstablishmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Establishment -> CustomerSessions
        modelBuilder.Entity<CustomerSession>()
            .HasOne(x => x.Establishment)
            .WithMany(x => x.CustomerSessions)
            .HasForeignKey(x => x.EstablishmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Establishment -> Orders
        modelBuilder.Entity<Order>()
            .HasOne(x => x.Establishment)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.EstablishmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
        .HasOne(x => x.Establishment)
        .WithMany()
        .HasForeignKey(x => x.EstablishmentId)
        .OnDelete(DeleteBehavior.Restrict);




    }

    private static readonly ValueConverter<DateTime, DateTime>
        UtcDateTimeConverter = new(
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        );
}

