using CargoHub.Api.Models;
using CargoHub.Api.Data.Converters;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace CargoHub.Api.Data;

public class AppDbContext : DbContext
{
    private readonly IDataProtector _protector;
    public AppDbContext(DbContextOptions<AppDbContext> options, IDataProtectionProvider provider) : base(options)
    {
        _protector = provider.CreateProtector("CargoHub.PersonalData");
    }
    //Automatic time changes
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = now;
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var encrypted = new EncryptedStringConverter(_protector);

        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

        modelBuilder.Entity<Client>(c =>
        {
            c.Property(x => x.ContactName).HasConversion(encrypted);
            c.Property(x => x.ContactPhone).HasConversion(encrypted);
            c.Property(x => x.ContactEmail).HasConversion(encrypted);
        });

        modelBuilder.Entity<Supplier>(s =>
        {
            s.Property(x => x.ContactName).HasConversion(encrypted);
            s.Property(x => x.ContactPhone).HasConversion(encrypted);
        });

        modelBuilder.Entity<Warehouse>(w =>
        {
            w.Property(x => x.ContactName).HasConversion(encrypted);
            w.Property(x => x.ContactPhone).HasConversion(encrypted);
            w.Property(x => x.ContactEmail).HasConversion(encrypted);
        });

        modelBuilder.Entity<Location>()
            .HasOne(l => l.Warehouse)
            .WithMany(w => w.Locations)
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Inventory>()
            .HasOne(i => i.Item)
            .WithMany(it => it.Inventories)
            .HasForeignKey(i => i.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Inventory>()
            .HasOne(i => i.Location)
            .WithMany()
            .HasForeignKey(i => i.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Item>()
            .HasOne(i => i.ItemGroup)                  
            .WithMany(g => g.Items)                    
            .HasForeignKey(i => i.ItemGroupId)         
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Item>()
            .HasOne(i => i.ItemLine)                  
            .WithMany(l => l.Items)                    
            .HasForeignKey(i => i.ItemLineId)         
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Item>()
            .HasOne(i => i.ItemType)                  
            .WithMany(t => t.Items)                    
            .HasForeignKey(i => i.ItemTypeId)         
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Shipment>()
            .HasOne<Order>()
            .WithMany()
            .HasForeignKey(s => s.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne<Client>()
            .WithMany()
            .HasForeignKey(o => o.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne<Client>()
            .WithMany()
            .HasForeignKey(o => o.ShipToClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne<Client>()
            .WithMany()
            .HasForeignKey(o => o.BillToClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(o => o.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne<Order>()
            .WithMany()
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne<Item>()
            .WithMany()
            .HasForeignKey(oi => oi.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<TransferItem>()
            .HasOne<Transfer>()
            .WithMany()
            .HasForeignKey(ti => ti.TransferId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TransferItem>()
            .HasOne<Item>()
            .WithMany()
            .HasForeignKey(ti => ti.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        //shipment item relationships
        modelBuilder.Entity<ShipmentItem>()
            .HasOne(si => si.Shipment)
            .WithMany(s => s.ShipmentItems)
            .HasForeignKey(si => si.ShipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ShipmentItem>()
            .HasOne(si => si.Item)
            .WithMany(i => i.ShipmentItems)
            .HasForeignKey(si => si.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Role>().HasIndex(r => r.Name).IsUnique();

        modelBuilder.Entity<Permission>()
            .HasIndex(p => new { p.RoleId, p.Resource, p.Method })
            .IsUnique();

        modelBuilder.Entity<User>()
            .Navigation(u => u.Role)
            .AutoInclude();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany()
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public DbSet<Item> Items => Set<Item>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<TransferItem> TransferItems => Set<TransferItem>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<ItemType> ItemTypes => Set<ItemType>();
    public DbSet<ItemLine> ItemLines => Set<ItemLine>();
    public DbSet<ItemGroup> ItemGroups => Set<ItemGroup>();
    public DbSet<ShipmentItem> ShipmentItems => Set<ShipmentItem>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
}
