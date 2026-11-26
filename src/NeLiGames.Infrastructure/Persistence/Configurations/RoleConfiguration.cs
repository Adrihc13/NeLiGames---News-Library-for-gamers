using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeLiGames.Domain.Common;

namespace NeLiGames.Infrastructure.Persistence.Configurations;

// Roles are reference data that must exist in every environment, so they are inserted
// by the migration itself (HasData) instead of the Development-only sample data seeder.
public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    // Fixed values: HasData compares them with the model snapshot, so random values
    // (Guid.NewGuid()) would produce a new migration every time.
    private const string UserRoleId = "31d81af5-380b-4b59-a8fb-fc214e72a88e";
    private const string ModeratorRoleId = "1065cd46-ff63-41dd-8b02-dcdc40c68e58";
    private const string AdminRoleId = "bde71f78-6138-4b28-bb77-1d1d6e063a50";

    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            CreateRole(UserRoleId, Roles.User, "ac55c0dc-7661-46f9-adda-d7f2f3c89360"),
            CreateRole(ModeratorRoleId, Roles.Moderator, "d8d360c3-b70f-47b4-ab46-be16275fb88f"),
            CreateRole(AdminRoleId, Roles.Admin, "6e84a202-b93b-40e4-9ccc-c70b6d03dcf3"));
    }

    private static IdentityRole CreateRole(
        string id,
        string name,
        string concurrencyStamp) =>
        new()
        {
            Id = id,
            Name = name,
            // Identity looks roles up by their normalized (upper-case) name.
            NormalizedName = name.ToUpperInvariant(),
            ConcurrencyStamp = concurrencyStamp
        };
}
