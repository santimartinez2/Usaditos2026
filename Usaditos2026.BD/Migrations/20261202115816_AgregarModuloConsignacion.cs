using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Usaditos2026.BD.Migrations
{
    /// <inheritdoc />
    public partial class AgregarModuloConsignacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeConsignante",
                table: "Productos",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProveedoraId",
                table: "Productos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LiquidacionConsignacionId",
                table: "ItemsPedido",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoProveedora",
                table: "ItemsPedido",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeConsignanteAplicado",
                table: "ItemsPedido",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeConsignante",
                table: "Categorias",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 50m);

            migrationBuilder.CreateTable(
                name: "Proveedoras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroProveedora = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    WhatsApp = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaAlta = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedoras", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiquidacionesConsignacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProveedoraId = table.Column<int>(type: "int", nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    MontoTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CantidadPrendas = table.Column<int>(type: "int", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidacionesConsignacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidacionesConsignacion_Proveedoras_ProveedoraId",
                        column: x => x.ProveedoraId,
                        principalTable: "Proveedoras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ProveedoraId",
                table: "Productos",
                column: "ProveedoraId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsPedido_LiquidacionConsignacionId",
                table: "ItemsPedido",
                column: "LiquidacionConsignacionId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidacionesConsignacion_ProveedoraId",
                table: "LiquidacionesConsignacion",
                column: "ProveedoraId");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedoras_NumeroProveedora",
                table: "Proveedoras",
                column: "NumeroProveedora",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemsPedido_LiquidacionesConsignacion_LiquidacionConsignacionId",
                table: "ItemsPedido",
                column: "LiquidacionConsignacionId",
                principalTable: "LiquidacionesConsignacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Proveedoras_ProveedoraId",
                table: "Productos",
                column: "ProveedoraId",
                principalTable: "Proveedoras",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemsPedido_LiquidacionesConsignacion_LiquidacionConsignacionId",
                table: "ItemsPedido");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Proveedoras_ProveedoraId",
                table: "Productos");

            migrationBuilder.DropTable(
                name: "LiquidacionesConsignacion");

            migrationBuilder.DropTable(
                name: "Proveedoras");

            migrationBuilder.DropIndex(
                name: "IX_Productos_ProveedoraId",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_ItemsPedido_LiquidacionConsignacionId",
                table: "ItemsPedido");

            migrationBuilder.DropColumn(
                name: "PorcentajeConsignante",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "ProveedoraId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "LiquidacionConsignacionId",
                table: "ItemsPedido");

            migrationBuilder.DropColumn(
                name: "MontoProveedora",
                table: "ItemsPedido");

            migrationBuilder.DropColumn(
                name: "PorcentajeConsignanteAplicado",
                table: "ItemsPedido");

            migrationBuilder.DropColumn(
                name: "PorcentajeConsignante",
                table: "Categorias");
        }
    }
}
