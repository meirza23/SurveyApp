using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class beforeIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuestionOption_Question_QuestionId",
                table: "QuestionOption");

            migrationBuilder.DropForeignKey(
                name: "FK_Surveys_Images_ImageId",
                table: "Surveys");

            migrationBuilder.RenameColumn(
                name: "isTemplate",
                table: "Surveys",
                newName: "IsTemplate");

            migrationBuilder.RenameColumn(
                name: "isArchived",
                table: "Surveys",
                newName: "IsArchived");

            migrationBuilder.RenameColumn(
                name: "Options",
                table: "QuestionOption",
                newName: "Option");

            migrationBuilder.AlterColumn<Guid>(
                name: "ImageId",
                table: "Surveys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MaxSelection",
                table: "SurveyQuestion",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "QuestionId",
                table: "QuestionOption",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionOption_Question_QuestionId",
                table: "QuestionOption",
                column: "QuestionId",
                principalTable: "Question",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Surveys_Images_ImageId",
                table: "Surveys",
                column: "ImageId",
                principalTable: "Images",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuestionOption_Question_QuestionId",
                table: "QuestionOption");

            migrationBuilder.DropForeignKey(
                name: "FK_Surveys_Images_ImageId",
                table: "Surveys");

            migrationBuilder.RenameColumn(
                name: "IsTemplate",
                table: "Surveys",
                newName: "isTemplate");

            migrationBuilder.RenameColumn(
                name: "IsArchived",
                table: "Surveys",
                newName: "isArchived");

            migrationBuilder.RenameColumn(
                name: "Option",
                table: "QuestionOption",
                newName: "Options");

            migrationBuilder.AlterColumn<Guid>(
                name: "ImageId",
                table: "Surveys",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<int>(
                name: "MaxSelection",
                table: "SurveyQuestion",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "QuestionId",
                table: "QuestionOption",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionOption_Question_QuestionId",
                table: "QuestionOption",
                column: "QuestionId",
                principalTable: "Question",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Surveys_Images_ImageId",
                table: "Surveys",
                column: "ImageId",
                principalTable: "Images",
                principalColumn: "Id");
        }
    }
}
