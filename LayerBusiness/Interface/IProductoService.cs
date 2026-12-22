using LayerEntity;


namespace LayerBusiness.Interface;

public interface IProductoService
{

    //RepositoryBD
    Task<List<Producto>> ListProduct();

    Task<Producto> ObtenerProducto(int idProducto);

    Task<Producto> Create(Producto entityProduct, Stream photo = null, string namePhoto = "");

    Task<Producto> Update(Producto entityProduct, Stream photo = null, string namePhoto = "");

    Task<List<Producto>> GetAllByExcel(Stream stream);
    Task<bool> Delete(int idProducto);
    Task<IEnumerable<Producto>> AddRange(List<Producto> productos);
}
