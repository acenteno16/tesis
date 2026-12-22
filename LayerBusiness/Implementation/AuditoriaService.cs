using LayerBusiness.Interface;
using LayerDataBase.Interface;
using LayerEntity;
using Microsoft.EntityFrameworkCore;

namespace LayerBusiness.Implementation;

public class AuditoriaService : IAuditoriaService
{
    private readonly IGenericRepository<Auditoria> _repositorioAuditoria;

    public AuditoriaService(IGenericRepository<Auditoria> repositorioAuditoria)
    {
        _repositorioAuditoria = repositorioAuditoria;
    }

    public async Task Registrar(int idUsuario, string accion, string entidad, string? idRegistro, string descripcion)
    {
        await _repositorioAuditoria.Create(new Auditoria
        {
            IdUsuario = idUsuario,
            Accion = accion,
            Entidad = entidad,
            IdRegistro = idRegistro,
            Descripcion = descripcion,
            FechaRegistro = DateTime.Now
        });
    }

    public async Task<List<Auditoria>> Listar()
    {
        IQueryable<Auditoria> query = await _repositorioAuditoria.Consult();
        return query
            .Include(a => a.IdUsuarioNavigation)
            .OrderByDescending(a => a.IdAuditoria)
            .ToList();
    }
}
