using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class ModuleCotizacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "responsable",
                table: "Negocio",
                type: "varchar(120)",
                unicode: false,
                maxLength: 120,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 192, DateTimeKind.Local).AddTicks(5339));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 192, DateTimeKind.Local).AddTicks(5353));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 192, DateTimeKind.Local).AddTicks(5355));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 192, DateTimeKind.Local).AddTicks(5357));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 192, DateTimeKind.Local).AddTicks(5358));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1945));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1964));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1967));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1969));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1971));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1974));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1976));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1978));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1981));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1983));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1985));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1988));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1990));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1993));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                columns: new[] { "controlador", "fechaRegistro", "paginaAccion" },
                values: new object[] { "Cotizacion", new DateTime(2026, 3, 30, 23, 25, 57, 195, DateTimeKind.Local).AddTicks(1996), "Cotizacion" });

            migrationBuilder.UpdateData(
                table: "Negocio",
                keyColumn: "idNegocio",
                keyValue: 1,
                columns: new[] { "nombre", "responsable" },
                values: new object[] { "CONNECT NETWORK SOLUTIONS", "EDUARDO BRONGERS" });

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 196, DateTimeKind.Local).AddTicks(1423));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 198, DateTimeKind.Local).AddTicks(2280));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 198, DateTimeKind.Local).AddTicks(2350));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 198, DateTimeKind.Local).AddTicks(2357));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 200, DateTimeKind.Local).AddTicks(8060));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 200, DateTimeKind.Local).AddTicks(8075));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 200, DateTimeKind.Local).AddTicks(8082));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(2974));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(2985));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(2988));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(2991));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(2994));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(2997));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3001));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3004));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3007));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3010));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3014));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3017));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3020));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3023));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3026));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3029));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 203, DateTimeKind.Local).AddTicks(3032));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 205, DateTimeKind.Local).AddTicks(2508));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 205, DateTimeKind.Local).AddTicks(2525));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 208, DateTimeKind.Local).AddTicks(4397));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 30, 23, 25, 57, 208, DateTimeKind.Local).AddTicks(4418));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "responsable",
                table: "Negocio");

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
                columns: new[] { "controlador", "fechaRegistro", "paginaAccion" },
                values: new object[] { null, new DateTime(2026, 3, 28, 17, 25, 23, 482, DateTimeKind.Local).AddTicks(7561), "Index" });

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
    }
}
