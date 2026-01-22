using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class feestable2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Fees_Grades_GradeId",
                table: "Fees");

            migrationBuilder.DropForeignKey(
                name: "FK_Fees_Sections_SectionId",
                table: "Fees");

            migrationBuilder.DropIndex(
                name: "IX_Fees_AcademicYear",
                table: "Fees");

            migrationBuilder.DropIndex(
                name: "IX_Fees_GradeId",
                table: "Fees");

            migrationBuilder.DropIndex(
                name: "IX_Fees_SectionId",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "AcademicYear",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "DescriptionEn",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "Fees");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "Fees");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AcademicYear",
                table: "Fees",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Fees",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionEn",
                table: "Fees",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Fees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GradeId",
                table: "Fees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectionId",
                table: "Fees",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fees_AcademicYear",
                table: "Fees",
                column: "AcademicYear");

            migrationBuilder.CreateIndex(
                name: "IX_Fees_GradeId",
                table: "Fees",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Fees_SectionId",
                table: "Fees",
                column: "SectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Fees_Grades_GradeId",
                table: "Fees",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fees_Sections_SectionId",
                table: "Fees",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
