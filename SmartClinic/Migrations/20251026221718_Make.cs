using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartClinic.Migrations
{
    /// <inheritdoc />
    public partial class Make : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctors_specializations_SpecializationId",
                table: "doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_doctors_specializations_SpecializationId1",
                table: "doctors");

            migrationBuilder.DropIndex(
                name: "IX_doctors_SpecializationId1",
                table: "doctors");

            migrationBuilder.DropColumn(
                name: "SpecializationId1",
                table: "doctors");

            migrationBuilder.AlterColumn<int>(
                name: "SpecializationId",
                table: "doctors",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_doctors_specializations_SpecializationId",
                table: "doctors",
                column: "SpecializationId",
                principalTable: "specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctors_specializations_SpecializationId",
                table: "doctors");

            migrationBuilder.AlterColumn<int>(
                name: "SpecializationId",
                table: "doctors",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SpecializationId1",
                table: "doctors",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_doctors_SpecializationId1",
                table: "doctors",
                column: "SpecializationId1");

            migrationBuilder.AddForeignKey(
                name: "FK_doctors_specializations_SpecializationId",
                table: "doctors",
                column: "SpecializationId",
                principalTable: "specializations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_doctors_specializations_SpecializationId1",
                table: "doctors",
                column: "SpecializationId1",
                principalTable: "specializations",
                principalColumn: "Id");
        }
    }
}
