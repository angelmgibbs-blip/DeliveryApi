using Microsoft.EntityFrameworkCore;
using DeliveryApi.Modules.Orders.Entities;
namespace DeliveryApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.CustomerName).HasMaxLength(150).IsRequired();
            entity.Property(o => o.DeliveryAddress).HasMaxLength(250).IsRequired();
            entity.Property(o => o.Status).HasMaxLength(50).IsRequired();
            entity.Property(o => o.TotalAmount).HasPrecision(10, 2);
        });
    }
}