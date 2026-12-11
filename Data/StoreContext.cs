
using System.Data.Entity;
using StroyMaterials.Models;

namespace StroyMaterials.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext() : base("name=StoreConnection")
        {
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CustomerOrder> CustomerOrders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>().ToTable("Users");
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<CustomerOrder>().ToTable("Orders");
            modelBuilder.Entity<OrderItem>().ToTable("OrderItems");
            modelBuilder.Entity<OrderStatus>().ToTable("OrderStatuses");
            modelBuilder.Entity<PickupPoint>().ToTable("PickupPoints");

            modelBuilder.Entity<CustomerOrder>()
                .HasRequired(x => x.OrderStatus)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.OrderStatusId);

            modelBuilder.Entity<CustomerOrder>()
                .HasRequired(x => x.PickupPoint)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.PickupPointId);

            modelBuilder.Entity<OrderItem>()
                .HasRequired(x => x.CustomerOrder)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.CustomerOrderId);

            modelBuilder.Entity<OrderItem>()
                .HasRequired(x => x.Product)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.ProductId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
