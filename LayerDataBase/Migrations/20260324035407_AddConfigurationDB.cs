using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddConfigurationDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 126, DateTimeKind.Local).AddTicks(2154));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 126, DateTimeKind.Local).AddTicks(2168));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 126, DateTimeKind.Local).AddTicks(2170));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 126, DateTimeKind.Local).AddTicks(2171));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 126, DateTimeKind.Local).AddTicks(2173));

            migrationBuilder.UpdateData(
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "valor",
                value: "edwin.noviembre.0306@gmail.com");

            migrationBuilder.UpdateData(
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "valor",
                value: "plpq ogir ilah plpu");

            migrationBuilder.InsertData(
                table: "Configuracion",
                columns: new[] { "Id", "propiedad", "recurso", "valor" },
                values: new object[,]
                {
                    { 13, "typeStorage", "ProviderStorage", "0" },
                    { 14, "pathLocalStorage", "StorageLocal", "C:\\SystemSale\\LocalStorage" }
                });

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3771));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3780));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3782));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3784));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3786));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3788));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3790));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3791));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3793));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3797));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3799));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3801));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3803));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3805));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(3807));

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 128, DateTimeKind.Local).AddTicks(6791));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 129, DateTimeKind.Local).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 129, DateTimeKind.Local).AddTicks(3278));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 129, DateTimeKind.Local).AddTicks(3281));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 130, DateTimeKind.Local).AddTicks(1688));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 130, DateTimeKind.Local).AddTicks(1694));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 130, DateTimeKind.Local).AddTicks(1696));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(69));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(75));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(76));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(78));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(105));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(107));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(108));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(110));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(111));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(113));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(114));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(116));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(117));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(118));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(120));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(121));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(123));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(6473));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 131, DateTimeKind.Local).AddTicks(6479));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 132, DateTimeKind.Local).AddTicks(6357));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 23, 21, 54, 7, 132, DateTimeKind.Local).AddTicks(6364));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 349, DateTimeKind.Local).AddTicks(1193));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 349, DateTimeKind.Local).AddTicks(1208));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 349, DateTimeKind.Local).AddTicks(1210));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 349, DateTimeKind.Local).AddTicks(1212));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 349, DateTimeKind.Local).AddTicks(1214));

            migrationBuilder.UpdateData(
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "valor",
                value: "cesarcerdacomputer@gmail.com");

            migrationBuilder.UpdateData(
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "valor",
                value: "Test123");

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5523));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5539));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5542));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5544));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5546));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5548));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5551));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5553));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5555));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5558));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5560));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5562));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5564));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5566));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(5568));

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 351, DateTimeKind.Local).AddTicks(8862));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 352, DateTimeKind.Local).AddTicks(5987));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 352, DateTimeKind.Local).AddTicks(5995));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 352, DateTimeKind.Local).AddTicks(5999));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 353, DateTimeKind.Local).AddTicks(5566));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 353, DateTimeKind.Local).AddTicks(5572));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 353, DateTimeKind.Local).AddTicks(5575));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4885));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4891));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4893));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4894));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4897));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4899));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4900));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4902));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4904));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4905));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4907));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4908));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4910));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4911));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4913));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4914));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 354, DateTimeKind.Local).AddTicks(4950));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 355, DateTimeKind.Local).AddTicks(1421));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 355, DateTimeKind.Local).AddTicks(1427));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 356, DateTimeKind.Local).AddTicks(2105));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 16, 0, 14, 5, 356, DateTimeKind.Local).AddTicks(2113));
        }
    }
}
