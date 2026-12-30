using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Data.Mappings
{
    public class CategoryMap : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(new Category
            {
                Id = Guid.Parse("2B8EF7AD-B259-4540-8B00-70A6771AFD47"),
                CategoryName = "Eğitim",
                CreatedBy = "Admin",
                CreatedDate = DateTime.Parse("2026-12-30 10:00:00")
            });
        }
    }
}
