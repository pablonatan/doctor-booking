using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261219165042_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CITIES",
            columns: table => new
            {
                ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                STATE = table.Column<string>(type: "NVARCHAR2(2)", maxLength: 2, nullable: false),
                TIME_ZONE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CITIES", x => x.ID);
            });

        migrationBuilder.CreateTable(
            name: "PLANS",
            columns: table => new
            {
                ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                    .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PLANS", x => x.ID);
            });

        migrationBuilder.CreateTable(
            name: "SPECIALTIES",
            columns: table => new
            {
                ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                    .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SPECIALTIES", x => x.ID);
            });

        migrationBuilder.CreateTable(
            name: "DOCTORS",
            columns: table => new
            {
                ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                    .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                NAME = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                LICENSE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                SPECIALTY_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                CITY_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                ADDRESS = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                ACTIVE = table.Column<bool>(type: "BOOLEAN", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DOCTORS", x => x.ID);
                table.ForeignKey(
                    name: "FK_DOCTORS_CITIES_CITY_ID",
                    column: x => x.CITY_ID,
                    principalTable: "CITIES",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DOCTORS_SPECIALTIES_SPECIALTY_ID",
                    column: x => x.SPECIALTY_ID,
                    principalTable: "SPECIALTIES",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PLAN_SPECIALTIES",
            columns: table => new
            {
                PLAN_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                SPECIALTY_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PLAN_SPECIALTIES", x => new { x.PLAN_ID, x.SPECIALTY_ID });
                table.ForeignKey(
                    name: "FK_PLAN_SPECIALTIES_PLANS_PLAN_ID",
                    column: x => x.PLAN_ID,
                    principalTable: "PLANS",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PLAN_SPECIALTIES_SPECIALTIES_SPECIALTY_ID",
                    column: x => x.SPECIALTY_ID,
                    principalTable: "SPECIALTIES",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SLOTS",
            columns: table => new
            {
                ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                    .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                DOCTOR_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                STARTS_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                ENDS_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                STATUS = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SLOTS", x => x.ID);
                table.CheckConstraint("CK_SLOTS_STATUS", "STATUS IN (''Available'', ''Booked'', ''Blocked'')");
                table.ForeignKey(
                    name: "FK_SLOTS_DOCTORS_DOCTOR_ID",
                    column: x => x.DOCTOR_ID,
                    principalTable: "DOCTORS",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CITIES_NAME",
            table: "CITIES",
            column: "NAME");

        migrationBuilder.CreateIndex(
            name: "IX_DOCTORS_CITY_ID",
            table: "DOCTORS",
            column: "CITY_ID");

        migrationBuilder.CreateIndex(
            name: "IX_DOCTORS_LICENSE",
            table: "DOCTORS",
            column: "LICENSE",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DOCTORS_SPECIALTY_ID_CITY_ID",
            table: "DOCTORS",
            columns: new[] { "SPECIALTY_ID", "CITY_ID" });

        migrationBuilder.CreateIndex(
            name: "IX_PLAN_SPECIALTIES_SPECIALTY_ID",
            table: "PLAN_SPECIALTIES",
            column: "SPECIALTY_ID");

        migrationBuilder.CreateIndex(
            name: "IX_SLOTS_DOCTOR_ID_STARTS_AT",
            table: "SLOTS",
            columns: new[] { "DOCTOR_ID", "STARTS_AT" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SLOTS_DOCTOR_ID_STARTS_AT_STATUS",
            table: "SLOTS",
            columns: new[] { "DOCTOR_ID", "STARTS_AT", "STATUS" });

        migrationBuilder.CreateIndex(
            name: "IX_SPECIALTIES_NAME",
            table: "SPECIALTIES",
            column: "NAME",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PLAN_SPECIALTIES");

        migrationBuilder.DropTable(
            name: "SLOTS");

        migrationBuilder.DropTable(
            name: "PLANS");

        migrationBuilder.DropTable(
            name: "DOCTORS");

        migrationBuilder.DropTable(
            name: "CITIES");

        migrationBuilder.DropTable(
            name: "SPECIALTIES");
    }
}
