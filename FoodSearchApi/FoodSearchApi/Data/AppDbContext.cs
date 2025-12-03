using FoodSearchApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodSearchApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<MenuItem> MenuItems { get; set; } = null!;
        public DbSet<Restaurant> Restaurants { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.ToTable("MenuItem");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.RestaurantId).HasColumnName("RestaurantId");
                entity.Property(e => e.Name).HasColumnName("Name");
                entity.Property(e => e.Description).HasColumnName("Description");
                entity.Property(e => e.MinDeliveryTime).HasColumnName("MinDeliveryTime");
                entity.Property(e => e.Price).HasColumnName("Price");
                entity.Property(e => e.Discount).HasColumnName("Discount");
                entity.Property(e => e.CustomRadius).HasColumnName("CustomRadius");
            });


            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.ToTable("Restaurant");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Name).HasColumnName("Name");
                entity.Property(e => e.Address).HasColumnName("Address");
                entity.Property(e => e.Lat).HasColumnName("Lat");
                entity.Property(e => e.Lon).HasColumnName("Lon");
                entity.Property(e => e.Cuisines).HasColumnName("Cuisines");
                entity.Property(e => e.AverageRating).HasColumnName("AverageRating");
                entity.Property(e => e.RatingCount).HasColumnName("RatingCount");
                entity.Property(e => e.DeliveryFee).HasColumnName("DeliveryFee");
                entity.Property(e => e.PrimaryTags).HasColumnName("PrimaryTags");
            });

        }
    }
}
