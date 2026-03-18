using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddMetadaNegocio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.InsertData(
                table: "Negocio",
                columns: new[] { "idNegocio", "correo", "direccion", "nombre", "nombreLogo", "numeroDocumento", "porcentajeImpuesto", "simboloMoneda", "telefono", "urlLogo" },
                values: new object[] { 1, "compuStore@gmail.com", "Frente a Farmacia Praga", null, null, "J7890K78", 15m, "C$", "89842228", null });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Negocio",
                keyColumn: "idNegocio",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7655));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7669));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7671));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7681));

            migrationBuilder.UpdateData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7683));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4303));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4312));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4314));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4316));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4320));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4322));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4342));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4344));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4347));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4349));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4351));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4353));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4356));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4358));

            migrationBuilder.UpdateData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4361));

            migrationBuilder.UpdateData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1,
                column: "fechaActualizacion",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(8564));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 896, DateTimeKind.Local).AddTicks(6691));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 896, DateTimeKind.Local).AddTicks(6699));

            migrationBuilder.UpdateData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 896, DateTimeKind.Local).AddTicks(6703));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 897, DateTimeKind.Local).AddTicks(6996));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 897, DateTimeKind.Local).AddTicks(7004));

            migrationBuilder.UpdateData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 897, DateTimeKind.Local).AddTicks(7006));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7780));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7786));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7788));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7790));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7792));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7793));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7795));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7796));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7798));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7800));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7802));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7804));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7805));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7807));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7808));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7811));

            migrationBuilder.UpdateData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7812));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 899, DateTimeKind.Local).AddTicks(5003));

            migrationBuilder.UpdateData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 899, DateTimeKind.Local).AddTicks(5012));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 900, DateTimeKind.Local).AddTicks(6427));

            migrationBuilder.UpdateData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2,
                column: "fechaRegistro",
                value: new DateTime(2026, 3, 15, 22, 27, 14, 900, DateTimeKind.Local).AddTicks(6435));
        }
    }
}
