using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using LayerEntity;

namespace LayerDataBase.DBContext;

public partial class VentaContext : DbContext
{
    public VentaContext()
    {
    }

    public VentaContext(DbContextOptions<VentaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categoria { get; set; }

    public virtual DbSet<Configuracion> Configuracion { get; set; }

    public virtual DbSet<DetalleVenta> DetalleVenta { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Negocio> Negocios { get; set; }

    public virtual DbSet<NumeroCorrelativo> NumeroCorrelativos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<RolMenu> RolMenus { get; set; }

    public virtual DbSet<TipoDocumentoVenta> TipoDocumentoVenta { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Venta> Venta { get; set; }
    public virtual DbSet<TipoCliente> TipoClientes { get; set; }
    public virtual DbSet<Cliente> Clientes { get; set; }
    public virtual DbSet<Auditoria> Auditorias { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region relational db settings
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__Categori__8A3D240C5315657F");

            entity.Property(e => e.IdCategoria).HasColumnName("idCategoria");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.EsActivo).HasColumnName("esActivo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");
            entity.HasData(
                new Categoria { IdCategoria = 1, Descripcion = "Computadoras", EsActivo = true, FechaRegistro = DateTime.Now },
                new Categoria { IdCategoria = 2, Descripcion = "Laptops", EsActivo = true, FechaRegistro = DateTime.Now },
                new Categoria { IdCategoria = 3, Descripcion = "Teclados", EsActivo = true, FechaRegistro = DateTime.Now },
                new Categoria { IdCategoria = 4, Descripcion = "Monitores", EsActivo = true, FechaRegistro = DateTime.Now },
                new Categoria { IdCategoria = 5, Descripcion = "Microfonos", EsActivo = true, FechaRegistro = DateTime.Now }
            );
        });

        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity.HasKey(e => e.Id);
                
            entity.Property(e => e.Propiedad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("propiedad");
            entity.Property(e => e.Recurso)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("recurso");
            entity.Property(e => e.Valor)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("valor");
            entity.HasData(
                new Configuracion { Id = 1, Recurso = "FireBase_Storage", Propiedad = "email", Valor = "compustoregranada@gmail.com" },
                new Configuracion { Id = 2, Recurso = "FireBase_Storage", Propiedad = "clave", Valor = "Test123" },
                new Configuracion { Id = 3, Recurso = "FireBase_Storage", Propiedad = "ruta", Valor = "sistemadeventasweb.firebasestorage.app" },
                new Configuracion { Id = 4, Recurso = "FireBase_Storage", Propiedad = "api_key", Valor = "Test123" },
                new Configuracion { Id = 5, Recurso = "FireBase_Storage", Propiedad = "carpeta_usuario", Valor = "IMAGENES_USUARIO" },
                new Configuracion { Id = 6, Recurso = "FireBase_Storage", Propiedad = "carpeta_producto", Valor = "IMAGENES_PRODUCTO" },
                new Configuracion { Id = 7, Recurso = "FireBase_Storage", Propiedad = "carpeta_logo", Valor = "IMAGENES_LOGO" },
                new Configuracion { Id = 8, Recurso = "Servicio_Correo", Propiedad = "correo", Valor = "edwin.noviembre.0306@gmail.com" },
                new Configuracion { Id = 9, Recurso = "Servicio_Correo", Propiedad = "clave", Valor = "plpq ogir ilah plpu" },
                new Configuracion { Id = 10, Recurso = "Servicio_Correo", Propiedad = "alias", Valor = "SistemaWebVentas.com" },
                new Configuracion { Id = 11, Recurso = "Servicio_Correo", Propiedad = "host", Valor = "smtp.gmail.com" },
                new Configuracion { Id = 12, Recurso = "Servicio_Correo", Propiedad = "puerto", Valor = "587" },
                new Configuracion { Id = 13, Recurso = "ProviderStorage", Propiedad = "typeStorage", Valor = "0" },
                new Configuracion { Id = 14, Recurso = "StorageLocal", Propiedad = "pathLocalStorage", Valor = @"C:\SystemSale\LocalStorage" }
            );
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasKey(e => e.IdDetalleVenta).HasName("PK__DetalleV__BFE2843F655EE542");

            entity.Property(e => e.IdDetalleVenta).HasColumnName("idDetalleVenta");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.CategoriaProducto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("categoriaProducto");
            entity.Property(e => e.DescripcionProducto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descripcionProducto");
            entity.Property(e => e.IdProducto).HasColumnName("idProducto");
            entity.Property(e => e.IdVenta).HasColumnName("idVenta");
            entity.Property(e => e.MarcaProducto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("marcaProducto");
            entity.Property(e => e.Precio)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("FK__DetalleVe__idPro__44FF419A");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.IdVenta)
                .HasConstraintName("FK__DetalleVe__idVen__440B1D61");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.IdMenu).HasName("PK__Menu__C26AF483E1911EA1");

            entity.ToTable("Menu");

            entity.Property(e => e.IdMenu).HasColumnName("idMenu");
            entity.Property(e => e.Controlador)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("controlador");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.EsActivo).HasColumnName("esActivo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.Icono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("icono");
            entity.Property(e => e.IdMenuPadre).HasColumnName("idMenuPadre");
            entity.Property(e => e.PaginaAccion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("paginaAccion");

            entity.HasOne(d => d.IdMenuPadreNavigation).WithMany(p => p.InverseIdMenuPadreNavigation)
                .HasForeignKey(d => d.IdMenuPadre)
                .HasConstraintName("FK__Menu__idMenuPadr__24927208");

            entity.HasData(
                new Menu { IdMenu = 1, Descripcion = "DashBoard", Controlador = "DashBoard", PaginaAccion = "Index", Icono = "fas fa-fw fa-tachometer-alt", EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 1 },
                new Menu { IdMenu = 2, Descripcion = "Administración", Controlador = null, PaginaAccion = null, Icono = "fas fa-fw fa-cog", IdMenuPadre = 2, EsActivo = true, FechaRegistro = DateTime.Now },
                new Menu { IdMenu = 3, Descripcion = "Inventario", Controlador = null, PaginaAccion = null, Icono = "fas fa-fw fa-clipboard-list", IdMenuPadre = 3, EsActivo = true, FechaRegistro = DateTime.Now },
                new Menu { IdMenu = 4, Descripcion = "Ventas", Controlador = null, PaginaAccion = null, Icono = "fas fa-fw fa-tags", EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 4 },
                new Menu { IdMenu = 5, Descripcion = "Reportes", Controlador = null, PaginaAccion = null, Icono = "fas fa-fw fa-chart-area", EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 5 },
                new Menu { IdMenu = 6, Descripcion = "Usuarios", Controlador = "Administracion", PaginaAccion = "Usuarios", Icono = null, EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 2 },
                new Menu { IdMenu = 7, Descripcion = "Negocio", Controlador = "Administracion", PaginaAccion = "Negocio", Icono = null, EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 2 },
                new Menu { IdMenu = 8, Descripcion = "Categorias", Controlador = "Inventario", PaginaAccion = "Categorias", Icono = null, EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 3 },
                new Menu { IdMenu = 9, Descripcion = "Productos", Controlador = "Inventario", PaginaAccion = "Productos", Icono = null, EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 3 },
                new Menu { IdMenu = 10, Descripcion = "Nueva Venta", Controlador = "Venta", PaginaAccion = "NuevaVenta", Icono = null, EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 4 },
                new Menu { IdMenu = 11, Descripcion = "Historial Venta", Controlador = "Venta", PaginaAccion = "HistorialVenta", Icono = null, EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 4 },
                new Menu { IdMenu = 12, Descripcion = "Reporte de Ventas", Controlador = "Reporte", PaginaAccion = "ReporteVentas", Icono = null, EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 5 },
                new Menu { IdMenu = 13, Descripcion = "Clientes", Controlador = "Clientes", PaginaAccion = "Index", Icono = "fa fa-user", EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 13 },
                new Menu { IdMenu = 14, Descripcion = "Tipo de clientes", Controlador = "Administracion", PaginaAccion = "TipoCliente", Icono = "fa fa-users", EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 2 },
                new Menu { IdMenu = 15, Descripcion = "Cotización", Controlador = "Cotizacion", PaginaAccion = "Cotizacion", Icono = "fa fa-money", EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 15 },
                new Menu { IdMenu = 16, Descripcion = "Auditoría", Controlador = "Auditoria", PaginaAccion = "Index", Icono = "fa fa-history", EsActivo = true, FechaRegistro = DateTime.Now, IdMenuPadre = 2 }
                );
        });

        modelBuilder.Entity<Negocio>(entity =>
        {
            entity.HasKey(e => e.IdNegocio).HasName("PK__Negocio__70E1E1072F7B6167");

            entity.ToTable("Negocio");

            entity.Property(e => e.IdNegocio)
                .ValueGeneratedNever()
                .HasColumnName("idNegocio");
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("correo");
            entity.Property(e => e.Direccion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.NombreLogo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreLogo");
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numeroDocumento");
            entity.Property(e => e.PorcentajeImpuesto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("porcentajeImpuesto");
            entity.Property(e => e.SimboloMoneda)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("simboloMoneda");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("telefono");
            entity.Property(e => e.UrlLogo)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("urlLogo");
            entity.Property(e => e.Responsable)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("responsable");
            entity.HasData(
                new Negocio { IdNegocio = 1, NumeroDocumento = "J7890K78", Nombre = "CONNECT NETWORK SOLUTIONS", Correo = "compuStore@gmail.com", Direccion = "Frente a Farmacia Praga", Telefono = "89842228", PorcentajeImpuesto = 15, SimboloMoneda = "C$", Responsable = "EDUARDO BRONGERS" }
            );
        });

        modelBuilder.Entity<NumeroCorrelativo>(entity =>
        {
            entity.HasKey(e => e.IdNumeroCorrelativo).HasName("PK__NumeroCo__25FB547E1807A290");

            entity.ToTable("NumeroCorrelativo");

            entity.Property(e => e.IdNumeroCorrelativo).HasColumnName("idNumeroCorrelativo");
            entity.Property(e => e.CantidadDigitos).HasColumnName("cantidadDigitos");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("fechaActualizacion");
            entity.Property(e => e.Gestion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("gestion");
            entity.Property(e => e.UltimoNumero).HasColumnName("ultimoNumero");
            entity.HasData(
                new NumeroCorrelativo { IdNumeroCorrelativo = 1, Gestion = "Venta", UltimoNumero = 7, CantidadDigitos = 6, FechaActualizacion = DateTime.Now }
            );
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__07F4A13247638D10");

            entity.ToTable("Producto");

            entity.Property(e => e.IdProducto).HasColumnName("idProducto");
            entity.Property(e => e.CodigoBarra)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("codigoBarra");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.EsActivo).HasColumnName("esActivo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.IdCategoria).HasColumnName("idCategoria");
            entity.Property(e => e.Marca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("marca");
            entity.Property(e => e.NombreImagen)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreImagen");
            entity.Property(e => e.Precio)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio");
            entity.Property(e => e.Stock).HasColumnName("stock");
            entity.Property(e => e.UrlImagen)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("urlImagen");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .HasConstraintName("FK__Producto__idCate__36B12243");

            entity.HasData(
                new Producto { IdProducto = 1, CodigoBarra = "505050", Descripcion = "Teclado Semi Mecanico Gamer Shiva K12", Marca = "REDRAGON", Precio = 750.00m, Stock = 10, EsActivo = true, FechaRegistro = DateTime.Now, IdCategoria = 3, NombreImagen = null, UrlImagen = null },
                new Producto { IdProducto = 2, CodigoBarra = "101010", Descripcion = "Computadora PC Core I5", Marca = "HALion", Precio = 200.00m, Stock = 15, EsActivo = true, FechaRegistro = DateTime.Now, IdCategoria = 1, NombreImagen = null, UrlImagen = null },
                new Producto { IdProducto = 3, CodigoBarra = "707070", Descripcion = "Monitor Mon Gamer de 32. 165HZ", Marca = "SAMSUNG", Precio = 100.00m, Stock = 25, EsActivo = true, FechaRegistro = DateTime.Now, IdCategoria = 4, NombreImagen = null, UrlImagen = null }
            );
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__3C872F768EC5E4DD");

            entity.ToTable("Rol");

            entity.Property(e => e.IdRol).HasColumnName("idRol");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.EsActivo).HasColumnName("esActivo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");

            entity.HasData(
                new Rol { IdRol = 1, Descripcion = "Administrador", EsActivo = true, FechaRegistro = DateTime.Now },
                new Rol { IdRol = 2, Descripcion = "Vendedor", EsActivo = true, FechaRegistro = DateTime.Now },
                new Rol { IdRol = 3, Descripcion = "Supervisor", EsActivo = true, FechaRegistro = DateTime.Now },
                new Rol { IdRol = 4, Descripcion = "Bodega", EsActivo = true, FechaRegistro = DateTime.Now }
            );
        });

        modelBuilder.Entity<RolMenu>(entity =>
        {
            entity.HasKey(e => e.IdRolMenu).HasName("PK__RolMenu__CD2045D8CC057869");

            entity.ToTable("RolMenu");

            entity.Property(e => e.IdRolMenu).HasColumnName("idRolMenu");
            entity.Property(e => e.EsActivo).HasColumnName("esActivo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.IdMenu).HasColumnName("idMenu");
            entity.Property(e => e.IdRol).HasColumnName("idRol");

            entity.HasOne(d => d.IdMenuNavigation).WithMany(p => p.RolMenus)
                .HasForeignKey(d => d.IdMenu)
                .HasConstraintName("FK__RolMenu__idMenu__2C3393D0");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.RolMenus)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK__RolMenu__idRol__2B3F6F97");

            entity.HasData(
                new RolMenu { IdRolMenu = 1, IdRol = 1, IdMenu = 1, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 2, IdRol = 1, IdMenu = 6, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 3, IdRol = 1, IdMenu = 7, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 4, IdRol = 1, IdMenu = 8, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 5, IdRol = 1, IdMenu = 9, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 6, IdRol = 1, IdMenu = 10, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 7, IdRol = 1, IdMenu = 11, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 8, IdRol = 1, IdMenu = 12, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 9, IdRol = 2, IdMenu = 10, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 10, IdRol = 2, IdMenu = 11, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 11, IdRol = 3, IdMenu = 8, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 12, IdRol = 3, IdMenu = 9, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 13, IdRol = 3, IdMenu = 10, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 14, IdRol = 3, IdMenu = 11, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 15, IdRol = 1, IdMenu = 13, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 16, IdRol = 1, IdMenu = 14, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 17, IdRol = 1, IdMenu = 15, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 18, IdRol = 4, IdMenu = 8, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 19, IdRol = 4, IdMenu = 9, EsActivo = true, FechaRegistro = DateTime.Now },
                new RolMenu { IdRolMenu = 20, IdRol = 1, IdMenu = 16, EsActivo = true, FechaRegistro = DateTime.Now }
            );
        });

        modelBuilder.Entity<TipoDocumentoVenta>(entity =>
        {
            entity.HasKey(e => e.IdTipoDocumentoVenta).HasName("PK__TipoDocu__A9D59AEECE765DB5");

            entity.Property(e => e.IdTipoDocumentoVenta).HasColumnName("idTipoDocumentoVenta");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.EsActivo).HasColumnName("esActivo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");

            entity.HasData(
                new TipoDocumentoVenta { IdTipoDocumentoVenta = 1, Descripcion = "Boleta", EsActivo = true, FechaRegistro = DateTime.Now },
                new TipoDocumentoVenta { IdTipoDocumentoVenta = 2, Descripcion = "Factura", EsActivo = true, FechaRegistro = DateTime.Now }
            );
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__645723A6879E51A7");

            entity.ToTable("Usuario");

            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.Clave)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("clave");
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("correo");
            entity.Property(e => e.EsActivo).HasColumnName("esActivo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.IdRol).HasColumnName("idRol");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.NombreFoto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreFoto");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("telefono");
            entity.Property(e => e.UrlFoto)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("urlFoto");
            entity.Property(e => e.SecretoAutenticador)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("secretoAutenticador");
            entity.Property(e => e.AutenticadorConfigurado).HasColumnName("autenticadorConfigurado");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK__Usuario__idRol__300424B4");

            entity.HasData(
                new Usuario { IdUsuario = 1, Nombre = "Cesar Cerda", Correo = "cesarcerdapercussion07@gmail.com", Telefono= "78216684", IdRol = 1, Clave = "ecd71870d1963316a97e3ac3408c9835ad8cf0f3c1bc703527c30265534f75ae", EsActivo = true, FechaRegistro = DateTime.Now, NombreFoto = "ea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG", UrlFoto = "https://firebasestorage.googleapis.com/v0/b/sistemadeventasweb.firebasestorage.app/o/IMAGENES_USUARIO%2Fea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG?alt=media&token=7cc20316-7f75-4d7c-87f8-198912919c76" },
                new Usuario { IdUsuario = 2, Nombre = "Pedro Cuadra", Correo = "edwin.noviembre.0306@gmail.com", Telefono = "78216684", IdRol = 1, Clave = "e3305d67b4a28bdb1f4a5d3c3b1e31c90dc8967bd0f3018b5577062152eba57d", EsActivo = true, FechaRegistro = DateTime.Now, NombreFoto = "ea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG", UrlFoto = "https://firebasestorage.googleapis.com/v0/b/sistemadeventasweb.firebasestorage.app/o/IMAGENES_USUARIO%2Fea5cd4eb7c3847f88dbdbb2cc05fb22a.JPG?alt=media&token=7cc20316-7f75-4d7c-87f8-198912919c76" }
            );
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.IdVenta).HasName("PK__Venta__077D5614CB3857FC");

            entity.Property(e => e.IdVenta).HasColumnName("idVenta");
            entity.Property(e => e.DocumentoCliente)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("documentoCliente");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.IdTipoDocumentoVenta).HasColumnName("idTipoDocumentoVenta");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.ImpuestoTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("impuestoTotal");
            entity.Property(e => e.NombreCliente)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nombreCliente");
            entity.Property(e => e.NumeroVenta)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("numeroVenta");
            entity.Property(e => e.SubTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("subTotal");
            entity.Property(e => e.Total).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdTipoDocumentoVentaNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdTipoDocumentoVenta)
                .HasConstraintName("FK__Venta__idTipoDoc__3F466844");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__Venta__idUsuario__403A8C7D");
            
            entity.HasOne(d => d.ClienteNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d=>d.IdCliente)
                .HasConstraintName("FK__Venta__idCliente__4EACB4E5");
        });

        modelBuilder.Entity<TipoCliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TipoClie__6A1FF3C3D8E2C4B3");
            entity.ToTable("TipoCliente");
            entity.Property(e => e.Id).HasColumnName("idTipoCliente");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cliente__3213E83F4D2F1C8E");
            entity.ToTable("Cliente");
            entity.Property(e => e.Id).HasColumnName("idCliente");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Documento)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("documento");
            entity.Property(e => e.NumeroRuc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("numeroRuc");
            entity.Property(e => e.Correo)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("correo");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");
            entity.Property(e => e.Activo)
                .HasColumnName("activo");

            entity.Property(e => e.IdTipoCliente).HasColumnName("idTipoCliente");

            entity.HasOne(d => d.TipoCliente)
                  .WithMany(p => p.Cliente)
                  .HasForeignKey(d => d.IdTipoCliente)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Auditoria>(entity =>
        {
            entity.HasKey(e => e.IdAuditoria);

            entity.ToTable("Auditoria");

            entity.Property(e => e.IdAuditoria).HasColumnName("idAuditoria");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.Accion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("accion");
            entity.Property(e => e.Entidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("entidad");
            entity.Property(e => e.IdRegistro)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("idRegistro");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaRegistro");

            entity.HasOne(d => d.IdUsuarioNavigation)
                .WithMany()
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Auditoria__idUsuario");
        });
        #endregion


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
