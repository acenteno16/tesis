using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class StatusTypeClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "TipoCliente",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 480, DateTimeKind.Local).AddTicks(3127));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 480, DateTimeKind.Local).AddTicks(3142));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 480, DateTimeKind.Local).AddTicks(3144));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 480, DateTimeKind.Local).AddTicks(3145));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 480, DateTimeKind.Local).AddTicks(3147));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7523));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7532));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7535));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7537));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7539));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7542));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7544));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7546));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7548));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7551));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7553));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7555));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7557));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7559));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7561));

            migrationBuilder.UpdateData(
                table: "Negocio",
                keyColumn: "idNegocio",
                keyValue: 1,
                column: "nombre",
                value: "Negocio 1");

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 483, DateTimeKind.Local).AddTicks(710));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 483, DateTimeKind.Local).AddTicks(7603));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 483, DateTimeKind.Local).AddTicks(7612));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 483, DateTimeKind.Local).AddTicks(7616));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 484, DateTimeKind.Local).AddTicks(6535));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 484, DateTimeKind.Local).AddTicks(6541));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 484, DateTimeKind.Local).AddTicks(6543));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5197));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5203));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5205));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5207));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5209));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5212));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5214));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5215));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5218));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5221));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5223));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5224));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5226));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5228));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 485, DateTimeKind.Local).AddTicks(5229));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 486, DateTimeKind.Local).AddTicks(1434));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 486, DateTimeKind.Local).AddTicks(1440));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 487, DateTimeKind.Local).AddTicks(1854));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 28, 17, 25, 23, 487, DateTimeKind.Local).AddTicks(1862));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "TipoCliente");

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
                table: "Negocio",
                keyColumn: "idNegocio",
                keyValue: 1,
                column: "nombre",
                value: null);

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
    }
}
