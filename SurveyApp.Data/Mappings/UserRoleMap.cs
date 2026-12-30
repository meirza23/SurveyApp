using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Data.Mappings
{
    public class UserRoleMap : IEntityTypeConfiguration<AppUserRole>
    {
        public void Configure(EntityTypeBuilder<AppUserRole> builder)
        {
			// Primary key
			builder.HasKey(r => new { r.UserId, r.RoleId });

			// Maps to the AspNetUserRoles table
			builder.ToTable("AspNetUserRoles");

			builder.HasData(new AppUserRole
			{
				UserId = Guid.Parse("D354D866-CB1B-48C6-B9F6-5D644BA1AD63"),
				RoleId = Guid.Parse("38AB9649-1EF0-41C6-A94D-3C3DCAA0DFEB")
			}
			);
		}
    }
}
