namespace Web.Models.ViewModels
{
    public class VMAuditoria
    {
        public int IdAuditoria { get; set; }

        public string? Usuario { get; set; }

        public string? Accion { get; set; }

        public string? Entidad { get; set; }

        public string? IdRegistro { get; set; }

        public string? Descripcion { get; set; }

        public string? FechaRegistro { get; set; }
    }
}
