using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SurveyApp.Entity.Entities;

namespace SurveyApp.Data.Mappings
{
    public class SurveyMap : IEntityTypeConfiguration<Survey>
    {
        public void Configure(EntityTypeBuilder<Survey> builder)
        {
            builder.HasData(new Survey
            {
                Id = Guid.Parse("6D0F2926-C908-406E-9599-A3142F11315C"),
                Title = "İşe Yeni Başlama Anketi",
                Description = "Bu anket işe yeni başlamış kişiler için hazırlanmıştır.",
                State = State.Yayında,
                ImageId = Guid.Parse("35E32589-7554-43A3-9E82-C54FD2C642A0"),
                CategoryId = Guid.Parse("2B8EF7AD-B259-4540-8B00-70A6771AFD47"),
                StartDate = DateTime.Parse("2026-12-30 13:55:00"),
                FinishDate = DateTime.Parse("2027-01-30 13:55:00"),
                IsArchived = false,
                IsTemplate = false,
                CreatedBy = "Admin",
                CreatedDate = DateTime.Parse("2026-12-30 13:00:00")
            });
        }
    }
}
