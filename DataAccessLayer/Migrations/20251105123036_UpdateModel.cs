using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DoctorTimeSlots",
                keyColumn: "SlotId",
                keyValue: 1L,
                column: "SlotDate",
                value: new DateOnly(2025, 11, 5));

            migrationBuilder.UpdateData(
                table: "DoctorTimeSlots",
                keyColumn: "SlotId",
                keyValue: 2L,
                column: "SlotDate",
                value: new DateOnly(2025, 11, 5));

            migrationBuilder.UpdateData(
                table: "DoctorTimeSlots",
                keyColumn: "SlotId",
                keyValue: 3L,
                column: "SlotDate",
                value: new DateOnly(2025, 11, 6));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "Email",
                value: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DoctorTimeSlots",
                keyColumn: "SlotId",
                keyValue: 1L,
                column: "SlotDate",
                value: new DateOnly(2025, 1, 2));

            migrationBuilder.UpdateData(
                table: "DoctorTimeSlots",
                keyColumn: "SlotId",
                keyValue: 2L,
                column: "SlotDate",
                value: new DateOnly(2025, 1, 2));

            migrationBuilder.UpdateData(
                table: "DoctorTimeSlots",
                keyColumn: "SlotId",
                keyValue: 3L,
                column: "SlotDate",
                value: new DateOnly(2025, 1, 3));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "Email",
                value: "admin@demo.local");
        }
    }
}
