using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class jsonEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Answers_QuestionOption_QuestionOptionId",
                table: "Answers");

            migrationBuilder.DropForeignKey(
                name: "FK_Answers_Question_QuestionId",
                table: "Answers");

            migrationBuilder.DropForeignKey(
                name: "FK_Answers_Surveys_SurveyId",
                table: "Answers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Answers",
                table: "Answers");

            migrationBuilder.DropIndex(
                name: "IX_Answers_QuestionOptionId",
                table: "Answers");

            migrationBuilder.DropColumn(
                name: "QuestionOptionId",
                table: "Answers");

            migrationBuilder.RenameTable(
                name: "Answers",
                newName: "products");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "products",
                newName: "value");

            migrationBuilder.RenameIndex(
                name: "IX_Answers_SurveyId",
                table: "products",
                newName: "IX_products_SurveyId");

            migrationBuilder.RenameIndex(
                name: "IX_Answers_QuestionId",
                table: "products",
                newName: "IX_products_QuestionId");

            migrationBuilder.AlterColumn<string>(
                name: "value",
                table: "products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "{}",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_products",
                table: "products",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_products_Question_QuestionId",
                table: "products",
                column: "QuestionId",
                principalTable: "Question",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_products_Surveys_SurveyId",
                table: "products",
                column: "SurveyId",
                principalTable: "Surveys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_Question_QuestionId",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "FK_products_Surveys_SurveyId",
                table: "products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_products",
                table: "products");

            migrationBuilder.RenameTable(
                name: "products",
                newName: "Answers");

            migrationBuilder.RenameColumn(
                name: "value",
                table: "Answers",
                newName: "Value");

            migrationBuilder.RenameIndex(
                name: "IX_products_SurveyId",
                table: "Answers",
                newName: "IX_Answers_SurveyId");

            migrationBuilder.RenameIndex(
                name: "IX_products_QuestionId",
                table: "Answers",
                newName: "IX_Answers_QuestionId");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "Answers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "QuestionOptionId",
                table: "Answers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Answers",
                table: "Answers",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Answers_QuestionOptionId",
                table: "Answers",
                column: "QuestionOptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Answers_QuestionOption_QuestionOptionId",
                table: "Answers",
                column: "QuestionOptionId",
                principalTable: "QuestionOption",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Answers_Question_QuestionId",
                table: "Answers",
                column: "QuestionId",
                principalTable: "Question",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Answers_Surveys_SurveyId",
                table: "Answers",
                column: "SurveyId",
                principalTable: "Surveys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
