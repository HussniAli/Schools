using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class exam2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AcademicYearId",
                table: "Exams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SemesterId",
                table: "Exams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Exams_AcademicYearId",
                table: "Exams",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_SemesterId",
                table: "Exams",
                column: "SemesterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_AcademicYears_AcademicYearId",
                table: "Exams",
                column: "AcademicYearId",
                principalTable: "AcademicYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_Semesters_SemesterId",
                table: "Exams",
                column: "SemesterId",
                principalTable: "Semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exams_AcademicYears_AcademicYearId",
                table: "Exams");

            migrationBuilder.DropForeignKey(
                name: "FK_Exams_Semesters_SemesterId",
                table: "Exams");

            migrationBuilder.DropIndex(
                name: "IX_Exams_AcademicYearId",
                table: "Exams");

            migrationBuilder.DropIndex(
                name: "IX_Exams_SemesterId",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "AcademicYearId",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "SemesterId",
                table: "Exams");
        }
    }
}
