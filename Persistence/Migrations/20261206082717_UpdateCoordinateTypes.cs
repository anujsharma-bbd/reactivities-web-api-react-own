using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations;

/// <inheritdoc />
public partial class _20261206082717_UpdateCoordinateTypes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<double>(
            name: "Longitude",
            table: "Activities",
            type: "REAL",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "INTEGER");

        migrationBuilder.AlterColumn<double>(
            name: "Lattitude",
            table: "Activities",
            type: "REAL",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "INTEGER");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<long>(
            name: "Longitude",
            table: "Activities",
            type: "INTEGER",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "REAL");

        migrationBuilder.AlterColumn<long>(
            name: "Lattitude",
            table: "Activities",
            type: "INTEGER",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "REAL");
    }
}
