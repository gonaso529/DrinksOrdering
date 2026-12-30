using DrinksOrdering.Enums;

namespace DrinksOrdering.Models;

public class Category
{
    public int Id { get; set; }
    public int EstablishmentId { get; set; }

    public Establishment? Establishment { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public bool IsVisible { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public int EstablishmentId { get; set; }

    public Establishment? Establishment { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public ICollection<ProductOptionGroup> OptionGroups { get; set; } = new List<ProductOptionGroup>();
}

public class ProductOptionGroup
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int MinSelections { get; set; }
    public int MaxSelections { get; set; } = 1;
    public ICollection<ProductOption> Options { get; set; } = new List<ProductOption>();
}

public class ProductOption
{
    public int Id { get; set; }
    public int ProductOptionGroupId { get; set; }
    public ProductOptionGroup? Group { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CustomerSession
{
    public int Id { get; set; }
    public int EstablishmentId { get; set; }

    public Establishment? Establishment { get; set; }
    public Guid Token { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime LastActivityAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public class Order
{
    public Guid PublicId { get; set; } = Guid.NewGuid();
    public Guid? ClientRequestId { get; set; }
    public int Id { get; set; }
    public int EstablishmentId { get; set; }

    public Establishment? Establishment { get; set; }
    public int OrderNumber { get; set; }
    public int CustomerSessionId { get; set; }
    public CustomerSession? CustomerSession { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public decimal Total { get; set; }
    public bool IsPrinted { get; set; }
    public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
    public OrderStatus OrderStatus { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string? Notes { get; set; }

}

public class OrderDetail
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal Subtotal { get; set; }

    public Order Order { get; set; } = null!;

    public Product Product { get; set; } = null!;
    public decimal LineTotal { get; set; }
    public List<OrderDetailOption> Options { get; set; } = new();
}

public class OrderDetailOption
{
    public int Id { get; set; }
    public int OrderDetailId { get; set; }
    public OrderDetail? OrderDetail { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
}

public class User
{
    public int Id { get; set; }

    public int EstablishmentId { get; set; }

    public Establishment? Establishment { get; set; }

    public string Username { get; set; } = string.Empty;

    public string NormalizedUsername { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Admin;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

}

public class Establishment
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Category> Categories { get; set; } = new List<Category>();

    public ICollection<CustomerSession> CustomerSessions { get; set; } = new List<CustomerSession>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public ICollection<User> Users { get; set; } = new List<User>();
}

public class Tab
{
    public int Id { get; set; }
    public int? EstablishmentId { get; set; }
    public string Key { get; set; } = "";   // menu, cart, tracking
    public string Name { get; set; } = "";
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
}
