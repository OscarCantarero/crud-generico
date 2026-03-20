using System;
using EjercicioAcademiaCRUDGenerico.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EjercicioAcademiaCRUDGenerico.Infrastructure.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260318170000_AddRowVersionConcurrency")]
    public partial class AddRowVersionConcurrency : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Categorias",
                type: "BLOB",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Sucursales",
                type: "BLOB",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Productos",
                type: "BLOB",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Supervisores",
                type: "BLOB",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Proveedores",
                type: "BLOB",
                rowVersion: true,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "RowVersion", table: "Categorias");
            migrationBuilder.DropColumn(name: "RowVersion", table: "Sucursales");
            migrationBuilder.DropColumn(name: "RowVersion", table: "Productos");
            migrationBuilder.DropColumn(name: "RowVersion", table: "Supervisores");
            migrationBuilder.DropColumn(name: "RowVersion", table: "Proveedores");
        }
    }
}
