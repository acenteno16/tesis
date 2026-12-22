using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Auditoria",
                columns: table => new
                {
                    idAuditoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idUsuario = table.Column<int>(type: "int", nullable: true),
                    accion = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    entidad = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    idRegistro = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    descripcion = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    fechaRegistro = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditoria", x => x.idAuditoria);
                    table.ForeignKey(
                        name: "FK__Auditoria__idUsuario",
                        column: x => x.idUsuario,
                        principalTable: "Usuario",
                        principalColumn: "idUsuario",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 742, DateTimeKind.Local).AddTicks(3826));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 742, DateTimeKind.Local).AddTicks(3843));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 742, DateTimeKind.Local).AddTicks(3845));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 742, DateTimeKind.Local).AddTicks(3846));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 742, DateTimeKind.Local).AddTicks(3848));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7394));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7404));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7406));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7408));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7413));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7415));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7417));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7419));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7421));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7432));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7434));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7436));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7439));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7441));

            migrationBuilder.InsertData(
                table: "Menu",
                columns: new[] { "idMenu", "controlador", "descripcion", "esActivo", "fechaRegistro", "icono", "idMenuPadre", "paginaAccion" },
                values: new object[] { 16, "Auditoria", "Auditoría", true, new DateTime(2026, 12, 22, 16, 54, 23, 744, DateTimeKind.Local).AddTicks(7443), "fa fa-history", 2, "Index" });

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 745, DateTimeKind.Local).AddTicks(838));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 745, DateTimeKind.Local).AddTicks(7690));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 745, DateTimeKind.Local).AddTicks(7697));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 745, DateTimeKind.Local).AddTicks(7701));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 746, DateTimeKind.Local).AddTicks(7446));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 746, DateTimeKind.Local).AddTicks(7471));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 746, DateTimeKind.Local).AddTicks(7474));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 746, DateTimeKind.Local).AddTicks(7477));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8473));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8486));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8488));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8489));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8492));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8493));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8495));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8496));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8498));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8499));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8501));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8503));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8504));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8506));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8507));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8508));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8510));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 18,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8511));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 19,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8513));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 748, DateTimeKind.Local).AddTicks(5096));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 748, DateTimeKind.Local).AddTicks(5104));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 750, DateTimeKind.Local).AddTicks(1759));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 22, 16, 54, 23, 750, DateTimeKind.Local).AddTicks(1773));

            migrationBuilder.InsertData(
                table: "RolMenu",
                columns: new[] { "idRolMenu", "esActivo", "fechaRegistro", "idMenu", "idRol" },
                values: new object[] { 20, true, new DateTime(2026, 12, 22, 16, 54, 23, 747, DateTimeKind.Local).AddTicks(8514), 16, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_idUsuario",
                table: "Auditoria",
                column: "idUsuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Auditoria");

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 16);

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

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 43, DateTimeKind.Local).AddTicks(1339));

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
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 18,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(952));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 19,
                column: "fechaRegistro",
                value: new DateTime(2026, 12, 19, 8, 56, 39, 44, DateTimeKind.Local).AddTicks(953));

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
        }
    }
}
