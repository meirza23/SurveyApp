using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SurveyMapSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("d354d866-cb1b-48c6-b9f6-5d644ba1ad63"),
                column: "IsActive",
                value: true);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CategoryName", "CreatedBy", "CreatedDate", "DeletedBy", "DeletedDate", "IsDeleted", "ModifiedBy", "ModifiedDate" },
                values: new object[] { new Guid("2b8ef7ad-b259-4540-8b00-70a6771afd47"), "Eğitim", "Admin", new DateTime(2026, 12, 30, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, null, null });

            migrationBuilder.InsertData(
                table: "Surveys",
                columns: new[] { "Id", "AppUserId", "CategoryId", "CreatedBy", "CreatedDate", "DeletedBy", "DeletedDate", "Description", "FinishDate", "ImageId", "IsArchived", "IsDeleted", "IsTemplate", "ModifiedBy", "ModifiedDate", "StartDate", "State", "Title" },
                values: new object[] { new Guid("6d0f2926-c908-406e-9599-a3142f11315c"), null, new Guid("2b8ef7ad-b259-4540-8b00-70a6771afd47"), "Admin", new DateTime(2026, 12, 30, 13, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Bu anket işe yeni başlamış kişiler için hazırlanmıştır.", new DateTime(2027, 1, 30, 13, 55, 0, 0, DateTimeKind.Unspecified), new Guid("35e32589-7554-43a3-9e82-c54fd2c642a0"), false, false, false, null, null, new DateTime(2026, 12, 30, 13, 55, 0, 0, DateTimeKind.Unspecified), 2, "İşe Yeni Başlama Anketi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Surveys",
                keyColumn: "Id",
                keyValue: new Guid("6d0f2926-c908-406e-9599-a3142f11315c"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("2b8ef7ad-b259-4540-8b00-70a6771afd47"));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("d354d866-cb1b-48c6-b9f6-5d644ba1ad63"),
                column: "IsActive",
                value: false);
        }
    }
}
