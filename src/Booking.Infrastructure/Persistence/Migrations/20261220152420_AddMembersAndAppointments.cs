using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261220152420_AddMembersAndAppointments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MEMBERS",
            columns: table => new
            {
                ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                    .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                PLAN_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                NAME = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                EMAIL = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MEMBERS", x => x.ID);
                table.ForeignKey(
                    name: "FK_MEMBERS_PLANS_PLAN_ID",
                    column: x => x.PLAN_ID,
                    principalTable: "PLANS",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "APPOINTMENTS",
            columns: table => new
            {
                ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                    .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                SLOT_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                MEMBER_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                STATUS = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                BOOKED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_APPOINTMENTS", x => x.ID);
                table.CheckConstraint("CK_APPOINTMENTS_STATUS", "STATUS IN (''Booked'', ''Canceled'')");
                table.ForeignKey(
                    name: "FK_APPOINTMENTS_MEMBERS_MEMBER_ID",
                    column: x => x.MEMBER_ID,
                    principalTable: "MEMBERS",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_APPOINTMENTS_SLOTS_SLOT_ID",
                    column: x => x.SLOT_ID,
                    principalTable: "SLOTS",
                    principalColumn: "ID",
                    onDelete: ReferentialAction.Restrict);
            });

        // Only one Booked appointment per slot. Canceled rows give NULL,
        // and Oracle leaves NULL out of the index (part 2 of the system design).
        migrationBuilder.Sql("""
            CREATE UNIQUE INDEX UX_APPOINTMENTS_BOOKED_SLOT
            ON APPOINTMENTS (CASE WHEN STATUS = 'Booked' THEN SLOT_ID END)
            """);

        migrationBuilder.CreateIndex(
            name: "IX_APPOINTMENTS_MEMBER_ID",
            table: "APPOINTMENTS",
            column: "MEMBER_ID");

        migrationBuilder.CreateIndex(
            name: "IX_APPOINTMENTS_SLOT_ID",
            table: "APPOINTMENTS",
            column: "SLOT_ID");

        migrationBuilder.CreateIndex(
            name: "IX_MEMBERS_EMAIL",
            table: "MEMBERS",
            column: "EMAIL",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MEMBERS_PLAN_ID",
            table: "MEMBERS",
            column: "PLAN_ID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "APPOINTMENTS");

        migrationBuilder.DropTable(
            name: "MEMBERS");
    }
}
