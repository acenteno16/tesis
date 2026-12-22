using System;

namespace LayerEntity;

public partial class Auditoria
{
    public int IdAuditoria { get; set; }

    public int? IdUsuario { get; set; }

    public string? Accion { get; set; }

    public string? Entidad { get; set; }

    public string? IdRegistro { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
