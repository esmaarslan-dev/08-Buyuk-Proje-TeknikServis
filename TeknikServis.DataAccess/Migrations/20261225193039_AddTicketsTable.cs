using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeknikServis.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261225193039_AddTicketsTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Ticket_Devices_DeviceId",
            table: "Ticket");

        migrationBuilder.DropForeignKey(
            name: "FK_Ticket_SpareParts_SparePartId",
            table: "Ticket");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Ticket",
            table: "Ticket");

        migrationBuilder.RenameTable(
            name: "Ticket",
            newName: "Tickets");

        migrationBuilder.RenameColumn(
            name: "IstermsAccepted",
            table: "Users",
            newName: "IsTermsAccepted");

        migrationBuilder.RenameColumn(
            name: "ProblemDDescription",
            table: "Tickets",
            newName: "ProblemDescription");

        migrationBuilder.RenameIndex(
            name: "IX_Ticket_SparePartId",
            table: "Tickets",
            newName: "IX_Tickets_SparePartId");

        migrationBuilder.RenameIndex(
            name: "IX_Ticket_DeviceId",
            table: "Tickets",
            newName: "IX_Tickets_DeviceId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Tickets",
            table: "Tickets",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Tickets_Devices_DeviceId",
            table: "Tickets",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Tickets_SpareParts_SparePartId",
            table: "Tickets",
            column: "SparePartId",
            principalTable: "SpareParts",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tickets_Devices_DeviceId",
            table: "Tickets");

        migrationBuilder.DropForeignKey(
            name: "FK_Tickets_SpareParts_SparePartId",
            table: "Tickets");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Tickets",
            table: "Tickets");

        migrationBuilder.RenameTable(
            name: "Tickets",
            newName: "Ticket");

        migrationBuilder.RenameColumn(
            name: "IsTermsAccepted",
            table: "Users",
            newName: "IstermsAccepted");

        migrationBuilder.RenameColumn(
            name: "ProblemDescription",
            table: "Ticket",
            newName: "ProblemDDescription");

        migrationBuilder.RenameIndex(
            name: "IX_Tickets_SparePartId",
            table: "Ticket",
            newName: "IX_Ticket_SparePartId");

        migrationBuilder.RenameIndex(
            name: "IX_Tickets_DeviceId",
            table: "Ticket",
            newName: "IX_Ticket_DeviceId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Ticket",
            table: "Ticket",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Ticket_Devices_DeviceId",
            table: "Ticket",
            column: "DeviceId",
            principalTable: "Devices",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Ticket_SpareParts_SparePartId",
            table: "Ticket",
            column: "SparePartId",
            principalTable: "SpareParts",
            principalColumn: "Id");
    }
}
