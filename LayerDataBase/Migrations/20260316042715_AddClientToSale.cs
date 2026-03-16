using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LayerDataBase.Migrations
{
    /// <inheritdoc />
    public partial class AddClientToSale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdCliente",
                table: "Venta",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Configuracion",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Configuracion",
                table: "Configuracion",
                column: "Id");

            migrationBuilder.InsertData(
                table: "Categoria",
                columns: new[] { "idCategoria", "descripcion", "esActivo", "fechaRegistro" },
                values: new object[,]
                {
                    { 1, "Computadoras", true, new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7655) },
                    { 2, "Laptops", true, new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7669) },
                    { 3, "Teclados", true, new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7671) },
                    { 4, "Monitores", true, new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7681) },
                    { 5, "Microfonos", true, new DateTime(2026, 3, 15, 22, 27, 14, 892, DateTimeKind.Local).AddTicks(7683) }
                });

            migrationBuilder.InsertData(
                table: "Configuracion",
                columns: new[] { "Id", "propiedad", "recurso", "valor" },
                values: new object[,]
                {
                    { 1, "email", "FireBase_Storage", "compustoregranada@gmail.com" },
                    { 2, "clave", "FireBase_Storage", "Test123" },
                    { 3, "ruta", "FireBase_Storage", "sistemadeventasweb.firebasestorage.app" },
                    { 4, "api_key", "FireBase_Storage", "Test123" },
                    { 5, "carpeta_usuario", "FireBase_Storage", "IMAGENES_USUARIO" },
                    { 6, "carpeta_producto", "FireBase_Storage", "IMAGENES_PRODUCTO" },
                    { 7, "carpeta_logo", "FireBase_Storage", "IMAGENES_LOGO" },
                    { 8, "correo", "Servicio_Correo", "cesarcerdacomputer@gmail.com" },
                    { 9, "clave", "Servicio_Correo", "Test123" },
                    { 10, "alias", "Servicio_Correo", "SistemaWebVentas.com" },
                    { 11, "host", "Servicio_Correo", "smtp.gmail.com" },
                    { 12, "puerto", "Servicio_Correo", "587" }
                });

            migrationBuilder.InsertData(
                table: "Menu",
                columns: new[] { "idMenu", "controlador", "descripcion", "esActivo", "fechaRegistro", "icono", "idMenuPadre", "paginaAccion" },
                values: new object[,]
                {
                    { 1, "DashBoard", "DashBoard", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4303), "fas fa-fw fa-tachometer-alt", 1, "Index" },
                    { 2, null, "Administración", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4312), "fas fa-fw fa-cog", 2, null },
                    { 3, null, "Inventario", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4314), "fas fa-fw fa-clipboard-list", 3, null },
                    { 4, null, "Ventas", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4316), "fas fa-fw fa-tags", 4, null },
                    { 5, null, "Reportes", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4320), "fas fa-fw fa-chart-area", 5, null },
                    { 13, "Clientes", "Clientes", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4356), "fa fa-user", 13, "Index" },
                    { 15, null, "Cotización", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4361), "fa fa-money", 15, "Index" }
                });

            migrationBuilder.InsertData(
                table: "NumeroCorrelativo",
                columns: new[] { "idNumeroCorrelativo", "cantidadDigitos", "fechaActualizacion", "gestion", "ultimoNumero" },
                values: new object[] { 1, 6, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(8564), "Venta", 7 });

            migrationBuilder.InsertData(
                table: "Rol",
                columns: new[] { "idRol", "descripcion", "esActivo", "fechaRegistro" },
                values: new object[,]
                {
                    { 1, "Administrador", true, new DateTime(2026, 3, 15, 22, 27, 14, 897, DateTimeKind.Local).AddTicks(6996) },
                    { 2, "Vendedor", true, new DateTime(2026, 3, 15, 22, 27, 14, 897, DateTimeKind.Local).AddTicks(7004) },
                    { 3, "Supervisor", true, new DateTime(2026, 3, 15, 22, 27, 14, 897, DateTimeKind.Local).AddTicks(7006) }
                });

            migrationBuilder.InsertData(
                table: "TipoDocumentoVenta",
                columns: new[] { "idTipoDocumentoVenta", "descripcion", "esActivo", "fechaRegistro" },
                values: new object[,]
                {
                    { 1, "Boleta", true, new DateTime(2026, 3, 15, 22, 27, 14, 899, DateTimeKind.Local).AddTicks(5003) },
                    { 2, "Factura", true, new DateTime(2026, 3, 15, 22, 27, 14, 899, DateTimeKind.Local).AddTicks(5012) }
                });

            migrationBuilder.InsertData(
                table: "Menu",
                columns: new[] { "idMenu", "controlador", "descripcion", "esActivo", "fechaRegistro", "icono", "idMenuPadre", "paginaAccion" },
                values: new object[,]
                {
                    { 6, "Administracion", "Usuarios", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4322), null, 2, "Usuarios" },
                    { 7, "Administracion", "Negocio", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4342), null, 2, "Negocio" },
                    { 8, "Inventario", "Categorias", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4344), null, 3, "Categorias" },
                    { 9, "Inventario", "Productos", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4347), null, 3, "Productos" },
                    { 10, "Venta", "Nueva Venta", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4349), null, 4, "NuevaVenta" },
                    { 11, "Venta", "Historial Venta", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4351), null, 4, "HistorialVenta" },
                    { 12, "Reporte", "Reporte de Ventas", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4353), null, 5, "ReporteVentas" },
                    { 14, "Administracion", "Tipo de clientes", true, new DateTime(2026, 3, 15, 22, 27, 14, 895, DateTimeKind.Local).AddTicks(4358), "fa fa-users", 2, "TipoCliente" }
                });

            migrationBuilder.InsertData(
                table: "Producto",
                columns: new[] { "idProducto", "codigoBarra", "descripcion", "esActivo", "fechaRegistro", "idCategoria", "marca", "nombreImagen", "precio", "stock", "urlImagen" },
                values: new object[,]
                {
                    { 1, "505050", "Teclado Semi Mecanico Gamer Shiva K12", true, new DateTime(2026, 3, 15, 22, 27, 14, 896, DateTimeKind.Local).AddTicks(6691), 3, "REDRAGON", null, 750.00m, 10, null },
                    { 2, "101010", "Computadora PC Core I5", true, new DateTime(2026, 3, 15, 22, 27, 14, 896, DateTimeKind.Local).AddTicks(6699), 1, "HALion", null, 200.00m, 15, null },
                    { 3, "707070", "Monitor Mon Gamer de 32. 165HZ", true, new DateTime(2026, 3, 15, 22, 27, 14, 896, DateTimeKind.Local).AddTicks(6703), 4, "SAMSUNG", null, 100.00m, 25, null }
                });

            migrationBuilder.InsertData(
                table: "RolMenu",
                columns: new[] { "idRolMenu", "esActivo", "fechaRegistro", "idMenu", "idRol" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7780), 1, 1 },
                    { 15, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7808), 13, 1 },
                    { 17, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7812), 15, 1 }
                });

            migrationBuilder.InsertData(
                table: "Usuario",
                columns: new[] { "idUsuario", "clave", "correo", "esActivo", "fechaRegistro", "idRol", "nombre", "nombreFoto", "telefono", "urlFoto" },
                values: new object[,]
                {
                    { 1, "ecd71870d1963316a97e3ac3408c9835ad8cf0f3c1bc703527c30265534f75ae", "cesarcerdapercussion07@gmail.com", true, new DateTime(2026, 3, 15, 22, 27, 14, 900, DateTimeKind.Local).AddTicks(6427), 1, "Cesar Cerda", "ea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG", "78216684", "https://firebasestorage.googleapis.com/v0/b/sistemadeventasweb.firebasestorage.app/o/IMAGENES_USUARIO%2Fea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG?alt=media&token=7cc20316-7f75-4d7c-87f8-198912919c76" },
                    { 2, "e3305d67b4a28bdb1f4a5d3c3b1e31c90dc8967bd0f3018b5577062152eba57d", "edwin.noviembre.0306@gmail.com", true, new DateTime(2026, 3, 15, 22, 27, 14, 900, DateTimeKind.Local).AddTicks(6435), 1, "Pedro Cuadra", "ea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG", "78216684", "https://firebasestorage.googleapis.com/v0/b/sistemadeventasweb.firebasestorage.app/o/IMAGENES_USUARIO%2Fea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG?alt=media&token=7cc20316-7f75-4d7c-87f8-198912919c76" }
                });

            migrationBuilder.InsertData(
                table: "RolMenu",
                columns: new[] { "idRolMenu", "esActivo", "fechaRegistro", "idMenu", "idRol" },
                values: new object[,]
                {
                    { 2, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7786), 6, 1 },
                    { 3, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7788), 7, 1 },
                    { 4, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7790), 8, 1 },
                    { 5, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7792), 9, 1 },
                    { 6, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7793), 10, 1 },
                    { 7, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7795), 11, 1 },
                    { 8, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7796), 12, 1 },
                    { 9, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7798), 10, 2 },
                    { 10, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7800), 11, 2 },
                    { 11, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7802), 8, 3 },
                    { 12, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7804), 9, 3 },
                    { 13, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7805), 10, 3 },
                    { 14, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7807), 11, 3 },
                    { 16, true, new DateTime(2026, 3, 15, 22, 27, 14, 898, DateTimeKind.Local).AddTicks(7811), 14, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Venta_IdCliente",
                table: "Venta",
                column: "IdCliente");

            migrationBuilder.AddForeignKey(
                name: "FK__Venta__idCliente__4EACB4E5",
                table: "Venta",
                column: "IdCliente",
                principalTable: "Cliente",
                principalColumn: "idCliente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Venta__idCliente__4EACB4E5",
                table: "Venta");

            migrationBuilder.DropIndex(
                name: "IX_Venta_IdCliente",
                table: "Venta");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Configuracion",
                table: "Configuracion");

            migrationBuilder.DeleteData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Configuracion",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "NumeroCorrelativo",
                keyColumn: "idNumeroCorrelativo",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Producto",
                keyColumn: "idProducto",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RolMenu",
                keyColumn: "idRolMenu",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TipoDocumentoVenta",
                keyColumn: "idTipoDocumentoVenta",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Usuario",
                keyColumn: "idUsuario",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categoria",
                keyColumn: "idCategoria",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "idRol",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Menu",
                keyColumn: "idMenu",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "IdCliente",
                table: "Venta");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Configuracion");
        }
    }
}
