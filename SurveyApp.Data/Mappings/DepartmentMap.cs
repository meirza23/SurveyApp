using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Data.Mappings
{
    public class DepartmentMap : IEntityTypeConfiguration<Department>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Department> builder)
        {
            builder.HasData(new Department
            {
                Id = Guid.Parse("8A8097A2-B8B3-4000-96FA-34ACF0142BBC"),
                Name = "İnsan Kaynakları",
                CreatedDate = DateTime.Parse("2026-01-01 00:00:00"),
                CreatedBy = "Admin",
                IsDeleted = false,
            });
        }
    }
}
