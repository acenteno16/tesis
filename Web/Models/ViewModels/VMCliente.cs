using LayerEntity;

namespace Web.Models.ViewModels
{
    public class VMCliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Documento { get; set; }
        public string NumeroRuc { get; set; }
        public string Correo { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
        public int IdTipoCliente { get; set; }
        public string TipoCliente { get; set; }
    }
}
