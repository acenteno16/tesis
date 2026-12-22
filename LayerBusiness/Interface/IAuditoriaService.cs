using LayerEntity;

namespace LayerBusiness.Interface;

public interface IAuditoriaService
{
    Task Registrar(int idUsuario, string accion, string entidad, string? idRegistro, string descripcion);

    Task<List<Auditoria>> Listar();
}
