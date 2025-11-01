using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartClinic.Migrations
{
    /// <inheritdoc />
    public partial class init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctors_clinics_ClinicId",
                table: "doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_doctors_specializations_SpecializationId",
                table: "doctors");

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
                name: "FK_doctors_clinics_ClinicId",
                table: "doctors",
                column: "ClinicId",
                principalTable: "clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctors_clinics_ClinicId",
                table: "doctors");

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

            migrationBuilder.AddForeignKey(
                name: "FK_doctors_clinics_ClinicId",
                table: "doctors",
                column: "ClinicId",
                principalTable: "clinics",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_doctors_specializations_SpecializationId",
                table: "doctors",
                column: "SpecializationId",
                principalTable: "specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
