using Microsoft.EntityFrameworkCore;
using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Data
{
    public class DataContext : DbContext
    {
        public DataContext() { }
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Performer> Performers { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Seller> Sellers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<RentalItem> RentalItems { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=RentalDatabase;Username=postgres;Password=luk10092007");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Title).IsRequired().HasColumnType("varchar(200)");

                b.HasOne(x => x.Genre)
                 .WithMany()
                 .HasForeignKey(x => x.GenreId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Rental>(b =>
            {
                b.HasKey(x => x.Id);

                b.HasOne(x => x.Customer)
                 .WithMany()
                 .HasForeignKey(x => x.CustomerId)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.Seller)
                 .WithMany()
                 .HasForeignKey(x => x.SellerId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RentalItem>(b =>
            {
                b.HasKey(x => x.Id);

                b.HasOne(x => x.Rental)
                 .WithMany(r => r.RentalItems)
                 .HasForeignKey(x => x.RentalId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.Product)
                 .WithMany(p => p.RentalItems)
                 .HasForeignKey(x => x.ProductId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Performers)
                .WithMany(p => p.Products)
                .UsingEntity(j => j.ToTable("Performers_Products"));

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Actors)
                .WithMany(a => a.Products)
                .UsingEntity(j => j.ToTable("Actors_Products"));

            base.OnModelCreating(modelBuilder);
        }
    }
}
