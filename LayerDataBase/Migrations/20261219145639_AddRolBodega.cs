using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddRolBodega : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 38, DateTimeKind.Local).AddTicks(6177));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 38, DateTimeKind.Local).AddTicks(6193));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 38, DateTimeKind.Local).AddTicks(6195));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 38, DateTimeKind.Local).AddTicks(6196));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 38, DateTimeKind.Local).AddTicks(6198));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(517));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(525));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(528));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(542));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(544));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(547));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(549));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(551));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(553));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(556));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(558));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(560));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(562));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(565));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(567));

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 41, DateTimeKind.Local).AddTicks(4428));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 42, DateTimeKind.Local).AddTicks(1931));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 42, DateTimeKind.Local).AddTicks(1943));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 42, DateTimeKind.Local).AddTicks(1946));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 43, DateTimeKind.Local).AddTicks(1328));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 43, DateTimeKind.Local).AddTicks(1335));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 43, DateTimeKind.Local).AddTicks(1337));

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM [Rol] WHERE [idRol] = 4)
                BEGIN
                    SET IDENTITY_INSERT [Rol] ON;
                    INSERT INTO [Rol] ([idRol], [descripcion], [esActivo], [fechaRegistro])
                    VALUES (4, N'Bodega', 1, GETDATE());
                    SET IDENTITY_INSERT [Rol] OFF;
                END");

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(908));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(914));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(916));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(918));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(920));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(922));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(932));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(934));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(936));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(937));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(939));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(941));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(942));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(945));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(947));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(949));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(950));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(7439));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(7445));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 45, DateTimeKind.Local).AddTicks(8676));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 45, DateTimeKind.Local).AddTicks(8683));

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM [RolMenu] WHERE [idRolMenu] = 18)
                BEGIN
                    SET IDENTITY_INSERT [RolMenu] ON;
                    INSERT INTO [RolMenu] ([idRolMenu], [esActivo], [fechaRegistro], [idMenu], [idRol])
                    VALUES (18, 1, GETDATE(), 8, 4);
                    SET IDENTITY_INSERT [RolMenu] OFF;
                END;

                IF NOT EXISTS (SELECT 1 FROM [RolMenu] WHERE [idRolMenu] = 19)
                BEGIN
                    SET IDENTITY_INSERT [RolMenu] ON;
                    INSERT INTO [RolMenu] ([idRolMenu], [esActivo], [fechaRegistro], [idMenu], [idRol])
                    VALUES (19, 1, GETDATE(), 9, 4);
                    SET IDENTITY_INSERT [RolMenu] OFF;
                END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 468, DateTimeKind.Local).AddTicks(6298));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 468, DateTimeKind.Local).AddTicks(6310));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 468, DateTimeKind.Local).AddTicks(6311));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 468, DateTimeKind.Local).AddTicks(6313));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 468, DateTimeKind.Local).AddTicks(6314));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6178));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6186));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6188));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6191));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6193));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6194));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6196));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6198));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6200));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6202));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6203));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6205));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6207));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6209));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(6210));

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 470, DateTimeKind.Local).AddTicks(9231));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 471, DateTimeKind.Local).AddTicks(5295));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 471, DateTimeKind.Local).AddTicks(5301));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 471, DateTimeKind.Local).AddTicks(5303));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 472, DateTimeKind.Local).AddTicks(3025));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 472, DateTimeKind.Local).AddTicks(3030));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 472, DateTimeKind.Local).AddTicks(3032));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(682));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(687));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(689));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(690));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(691));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(693));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(695));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(696));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(697));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(699));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(700));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(702));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(703));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(712));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(713));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(714));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(716));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(7750));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 473, DateTimeKind.Local).AddTicks(7755));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 474, DateTimeKind.Local).AddTicks(7175));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 18, 17, 43, 16, 474, DateTimeKind.Local).AddTicks(7180));
        }
    }
}
