using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OceanaAura.Domain.Common;
using OceanaAura.Domain.Entities;
using OceanaAura.Domain.Entities.LookUp;
using OceanaAura.Domain.Entities.ProductsEntities;
using OceanaAura.Persistence.Configurations;
using System.Reflection.Emit;
using System.Security.Claims;

namespace OceanaAura.Persistence.AppDbContext
{
    public class OeanaAuraDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OeanaAuraDbContext(DbContextOptions<OeanaAuraDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public DbSet<ContactUs> ContactUs { get; set; }
        //public DbSet<Order> Order { get; set; }
        //public DbSet<Invoice> Invoice { get; set; }
        public DbSet<LookUpEntity> lookups { get; set; }
        public DbSet<LookUpCategory> lookUpCategories { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<AdditionalProduct> additionalProducts { get; set; }
        public DbSet<ProductSize> productSizes { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Invoice> invoices { get; set; }
        public DbSet<Feedback> feedbacks { get; set; }
        public DbSet<BottleImg> bottleImgs { get; set; }
        public DbSet<OptionInventory> OptionInventories { get; set; }
        public DbSet<ProductVariantInventory> ProductVariantInventories { get; set; } = default!;
        public DbSet<CustomizeInventory> CustomizeInventories => Set<CustomizeInventory>();

        public DbSet<Product> products { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(OeanaAuraDbContext).Assembly);
            SeedLookUp.Seed(builder);
            // Match the decimal(18,2) columns already present in the migrations.
            builder.Entity<Product>().Property(x => x.PriceJOR).HasColumnType("decimal(18,2)");
            builder.Entity<Product>().Property(x => x.PriceUAE).HasColumnType("decimal(18,2)");
            builder.Entity<Product>().Property(x => x.PriceUSD).HasColumnType("decimal(18,2)");
            builder.Entity<ProductSize>().Property(x => x.PriceJOR).HasColumnType("decimal(18,2)");
            builder.Entity<ProductSize>().Property(x => x.PriceUAE).HasColumnType("decimal(18,2)");
            builder.Entity<ProductSize>().Property(x => x.PriceUSD).HasColumnType("decimal(18,2)");
            builder.Entity<AdditionalProduct>().Property(x => x.PriceJOR).HasColumnType("decimal(18,2)");
            builder.Entity<AdditionalProduct>().Property(x => x.PriceUAE).HasColumnType("decimal(18,2)");
            builder.Entity<AdditionalProduct>().Property(x => x.PriceUSD).HasColumnType("decimal(18,2)");
            builder.Entity<Cart>().Property(x => x.CustomizationFees).HasColumnType("decimal(18,2)");
            builder.Entity<Cart>().Property(x => x.LidPrice).HasColumnType("decimal(18,2)");
            builder.Entity<Cart>().Property(x => x.ProductPrice).HasColumnType("decimal(18,2)");
            builder.Entity<Cart>().Property(x => x.Shipping).HasColumnType("decimal(18,2)");
            builder.Entity<Cart>().Property(x => x.TotalPrice).HasColumnType("decimal(18,2)");
            builder.Entity<Order>().Property(x => x.BlackFridayDiscount).HasColumnType("decimal(18,2)");
            builder.Entity<Cart>().HasKey(x => x.CartId);
            builder.Entity<Cart>().HasOne(tc => tc.Order)
              .WithMany(t => t.carts)
              .HasForeignKey(tc => tc.OrderId)
              .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ProductVariantInventory>(b =>
            {
                b.HasIndex(x => new { x.BottleId, x.ColorId, x.SizeId, x.LidId }).IsUnique();

                // optional: restrict deletes
                b.HasOne<LookUpEntity>().WithMany()
                    .HasForeignKey(x => x.ColorId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<LookUpEntity>().WithMany()
                    .HasForeignKey(x => x.SizeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            builder.Entity<OptionInventory>()
        .HasIndex(x => new { x.ColorId, x.SizeId, x.RegionId })
        .IsUnique();
            builder.Entity<CustomizeInventory>(e =>
            {
                e.HasIndex(x => new { x.SizeId, x.ColorId, x.LidId, x.RegionId }).IsUnique(); // one row per combo
                e.Property(x => x.RowVersion).IsRowVersion();
            });
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();
            var userClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedOn = DateTime.Now;
                    entry.Entity.CreatedBy = userClaim;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifyOn = DateTime.Now;
                    entry.Entity.ModifyBy = userClaim;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
