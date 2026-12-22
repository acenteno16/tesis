using LayerBusiness.Interface;
using LayerDataBase.Interface;
using LayerEntity;
using LayerEntity.Enum;
using Microsoft.EntityFrameworkCore;


namespace LayerBusiness.Implementation;

public class ProductoService : IProductoService
{
    private readonly IGenericRepository<Producto> _repositoryProducto;
    private readonly IGenericRepository<DetalleVenta> _repositoryVenta;
    private readonly Dictionary<TypeStorage, IProviderStorage> _providerStorage;
    private readonly IUtilitiesService _utilitiesService;
    private readonly IExcelService _excelService;


    public ProductoService
    (
        IGenericRepository<Producto> repositoryProducto,
        IEnumerable<IProviderStorage> providerStorage,
        IUtilitiesService UtilitiesService,
        IExcelService excelService,
        IGenericRepository<DetalleVenta> repositoryVenta
    )

    {
        _repositoryProducto = repositoryProducto;
        _providerStorage = providerStorage.ToDictionary(provider => provider.TypeStorage, provider => provider);
        _utilitiesService = UtilitiesService;
        _excelService = excelService;
        _repositoryVenta = repositoryVenta;
    }

    public async Task<List<Producto>> ListProduct()
    {
        IQueryable<Producto> query = await _repositoryProducto.Consult();
        return query.Include(c => c.IdCategoriaNavigation).ToList();
    }

    public async Task<Producto> ObtenerProducto(int idProducto)
    {
        return await _repositoryProducto.Get(p => p.IdProducto == idProducto);
    }


    public async Task<Producto> Create(Producto entityProduct, Stream photo = null, string namePhoto = "")
    {
        //consultando a la base de datos si existe el codigo de barra
        Producto producto_existe = await _repositoryProducto.Get(p => p.CodigoBarra == entityProduct.CodigoBarra);

        if (producto_existe != null)
        {
            throw new TaskCanceledException("El producto ya existe");
        }
        try
        {
            entityProduct.NombreImagen = namePhoto;
            if (photo != null)
            {
                TypeStorage typeStorage = await _utilitiesService.GetStorageType();
                var servicesStorage = _providerStorage[typeStorage];
                string responsePhoto = await servicesStorage.LoadStorage(photo, "carpeta_producto", namePhoto);
                entityProduct.UrlImagen = responsePhoto;
            }

            Producto producto_creado = await _repositoryProducto.Create(entityProduct);

            if (producto_creado.IdProducto == 0)
            {
                throw new TaskCanceledException("No se pudo crear el producto");
            }

            IQueryable<Producto> query = await _repositoryProducto.Consult(p => p.IdProducto == producto_creado.IdProducto);
            producto_creado = query.Include(c => c.IdCategoriaNavigation).First();
            return producto_creado;
        }
        catch
        {
            throw;
        }
    }


    public async Task<Producto> Update(Producto entityProduct, Stream photo = null, string namePhoto = "")
    {
        //consultando a la base de datos si existe el codigo de barra
        Producto producto_existe = await _repositoryProducto.Get(p => p.CodigoBarra == entityProduct.CodigoBarra);

        if (producto_existe == null)
        {
            throw new TaskCanceledException("El producto no existe");
        }
        try
        {
            IQueryable<Producto> queryProducto = await _repositoryProducto.Consult(p => p.IdProducto == entityProduct.IdProducto);
            Producto producto_a_editar = queryProducto.First();//el primero que se obtega con los parametros

            producto_a_editar.CodigoBarra = entityProduct.CodigoBarra;
            producto_a_editar.Marca = entityProduct.Marca;
            producto_a_editar.Descripcion = entityProduct.Descripcion;
            producto_a_editar.IdCategoria = entityProduct.IdCategoria;
            producto_a_editar.Stock = entityProduct.Stock;
            producto_a_editar.Precio = entityProduct.Precio;
            producto_a_editar.EsActivo = entityProduct.EsActivo;

            if (string.IsNullOrEmpty(producto_a_editar.NombreImagen))
            {
                producto_a_editar.NombreImagen = namePhoto;
            }

            if (photo != null)
            {
                TypeStorage typeStorage = await _utilitiesService.GetStorageType();
                var servicesStorage = _providerStorage[typeStorage];
                string responsePhoto = await servicesStorage.LoadStorage(photo, "carpeta_producto", producto_a_editar.NombreImagen);
                producto_a_editar.UrlImagen = responsePhoto;
            }

            bool respuesta = await _repositoryProducto.Update(producto_a_editar);

            if (!respuesta)
            {
                throw new TaskCanceledException("No se pudo editar el producto");
            }

            Producto producto_actualizado = queryProducto.Include(c => c.IdCategoriaNavigation).First();
            return producto_actualizado;
        }
        catch
        {
            throw;
        }
    }

    public async Task<bool> Delete(int idProducto)
    {
        try
        {
            Producto producto_econtrado = await _repositoryProducto.Get(p => p.IdProducto == idProducto);
            if (producto_econtrado == null)
            {
                throw new TaskCanceledException("El producto no existe");
            }
            string nombreImagen = producto_econtrado.NombreImagen;


            var productAssociatedSale = await _repositoryVenta.Get(v => v.IdProducto == idProducto);
            if(productAssociatedSale != null)
            {
                throw new TaskCanceledException("No se puede eliminar el producto porque esta asociado a una venta");
            }

            bool respuesta = await _repositoryProducto.Delete(producto_econtrado);
            
            if (respuesta && !string.IsNullOrEmpty(nombreImagen))
            {
                TypeStorage typeStorage = await _utilitiesService.GetStorageType();
                var servicesStorage = _providerStorage[typeStorage];
                await servicesStorage.DeleteStorage("carpeta_producto", nombreImagen);
            }
            return true;
        }
        catch
        {
            throw;
        }
    }

    public async Task<List<Producto>> GetAllByExcel(Stream stream)
    {
        try
        {
            Dictionary<string, string> mappingColumn = new Dictionary<string, string>()
            {
                { "CodigoBarra", "CodigoBarra" },
                { "Marca", "Marca" },
                { "Descripcion", "Descripcion" },
                { "Categoria", "IdCategoria" },
                { "Stock", "Stock" },
                { "Precio", "Precio" }
            };

            var products = await _excelService.ReaderExcel<Producto>(stream, mappingColumn);

            return products;
        }
        catch
        {
            throw;
        }
    }

    public async Task<IEnumerable<Producto>> AddRange(List<Producto> productos)
    {
        try
        {
            if (!productos.Any())
            {
                throw new TaskCanceledException("No se encontraron productos para agregar");
            }

            string[] codeBarra = productos.Select(p => p.CodigoBarra).ToArray();
            var searchProducts = await _repositoryProducto
                .Consult(p => codeBarra.Contains(p.CodigoBarra));

            if (searchProducts.ToArray().Any())
            {
                throw new TaskCanceledException();
            }

            foreach (var producto in productos)
            {
                producto.EsActivo = true;
                producto.FechaRegistro = DateTime.Now;
            }

            var productsCreated = await _repositoryProducto.CreateRange(productos);

            if (productsCreated == null)
            {
                throw new TaskCanceledException();
            }

            int[] idProductsCreated = productsCreated.Select(p => p.IdProducto).ToArray();

            var query = await _repositoryProducto
                .Consult(p => idProductsCreated.Contains(p.IdProducto));

            var productsCreatedWithCategory = query.Include(c => c.IdCategoriaNavigation).ToList();
            return productsCreatedWithCategory;
        }
        catch
        {
            throw;
        }
    }
}
