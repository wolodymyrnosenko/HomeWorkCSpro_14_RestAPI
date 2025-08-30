using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        // Seed some basic data for quick start (categories + products)
        var cat1 = new Category { Id = Guid.NewGuid(), Name = "Books", CreatedUtc = DateTime.UtcNow };
        var cat2 = new Category { Id = Guid.NewGuid(), Name = "Electronics", CreatedUtc = DateTime.UtcNow };

        var prod1 = new Product
        {
            Id = Guid.NewGuid(),
            Name = "C# in Depth (4th Edition)",
            Description = "Advanced C# programming book",
            Price = 49.99m,
            CategoryId = cat1.Id,
            Stock = 20,
            Sku = "BOOK-CSHARP-DEPTH",
            CreatedUtc = DateTime.UtcNow
        };
        var prod2 = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Wireless Mouse",
            Description = "Ergonomic 2.4GHz mouse",
            Price = 19.90m,
            CategoryId = cat2.Id,
            Stock = 50,
            Sku = "ELEC-MOUSE-24G",
            CreatedUtc = DateTime.UtcNow
        };

        modelBuilder.Entity<Category>().HasData(cat1, cat2);
        modelBuilder.Entity<Product>().HasData(prod1, prod2);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        var now = DateTime.UtcNow;
        foreach (var e in entries)
        {
            if (e.State == EntityState.Modified)
            {
                e.Entity.UpdatedUtc = now;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
