using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConvertExamTypeToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Convert Exams.ExamType from nvarchar(50) -> int:
            // 0 = Offline, 1 = Online
            // Any legacy values like 'General' or NULL will become 0.

            migrationBuilder.DropIndex(
                name: "IX_Exams_ExamType",
                table: "Exams");

            migrationBuilder.AddColumn<int>(
                name: "ExamType_Temp",
                table: "Exams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
UPDATE [Exams]
SET [ExamType_Temp] =
    CASE
        WHEN [ExamType] = N'Online' THEN 1
        WHEN [ExamType] = N'1' THEN 1
        ELSE 0
    END
");

            migrationBuilder.DropColumn(
                name: "ExamType",
                table: "Exams");

            migrationBuilder.RenameColumn(
                name: "ExamType_Temp",
                table: "Exams",
                newName: "ExamType");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_ExamType",
                table: "Exams",
                column: "ExamType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Convert back from int -> nvarchar(50)

            migrationBuilder.DropIndex(
                name: "IX_Exams_ExamType",
                table: "Exams");

            migrationBuilder.AddColumn<string>(
                name: "ExamType_Temp",
                table: "Exams",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Offline");

            migrationBuilder.Sql(@"
UPDATE [Exams]
SET [ExamType_Temp] =
    CASE
        WHEN [ExamType] = 1 THEN N'Online'
        ELSE N'Offline'
    END
");

            migrationBuilder.DropColumn(
                name: "ExamType",
                table: "Exams");

            migrationBuilder.RenameColumn(
                name: "ExamType_Temp",
                table: "Exams",
                newName: "ExamType");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_ExamType",
                table: "Exams",
                column: "ExamType");
        }
    }
}
