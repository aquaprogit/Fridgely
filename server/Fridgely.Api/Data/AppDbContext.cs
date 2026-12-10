using Fridgely.Api.Families;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityUserContext<User, Guid>(options)
{
    public DbSet<Family> Families => Set<Family>();

    public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Family>(family =>
        {
            family.Property(f => f.Name).HasMaxLength(Family.NameMaxLength);
            family.Property(f => f.InviteCode).HasMaxLength(InviteCode.Length);
            family.HasIndex(f => f.InviteCode).IsUnique();
        });

        builder.Entity<FamilyMember>(member =>
        {
            member.HasKey(m => new { m.FamilyId, m.UserId });

            // One family per user for now. Drop the uniqueness to allow more.
            member.HasIndex(m => m.UserId).IsUnique();
        });

        builder.Entity<Product>(product =>
        {
            product.Property(p => p.Barcode).HasMaxLength(Product.BarcodeMaxLength);
            product.Property(p => p.Name).HasMaxLength(Product.NameMaxLength);
            product.Property(p => p.Brand).HasMaxLength(Product.BrandMaxLength);
            product.Property(p => p.PackageSize).HasMaxLength(Product.PackageSizeMaxLength);
            product.Property(p => p.ImageUrl).HasMaxLength(Product.ImageUrlMaxLength);
            product.Property(p => p.EnglishCategory).HasMaxLength(Product.EnglishCategoryMaxLength);
            product.HasIndex(p => p.Barcode).IsUnique();
        });

        builder.Entity<InventoryItem>(item =>
        {
            item.Property(i => i.Id).ValueGeneratedNever();
            item.HasOne(i => i.Product).WithMany().OnDelete(DeleteBehavior.Restrict);
            item.HasIndex(i => new { i.FamilyId, i.ExpiresOn });
        });
    }
}