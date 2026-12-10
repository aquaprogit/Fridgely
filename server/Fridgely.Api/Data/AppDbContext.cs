using Fridgely.Api.Families;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fridgely.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityUserContext<User, Guid>(options)
{
    public DbSet<Family> Families => Set<Family>();

    public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();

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
    }
}