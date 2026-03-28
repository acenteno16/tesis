using LayerEntity;

namespace Web.Models.ViewModels
{
    public class VMTipoCliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }

        //public ICollection<VMCliente> Clientes { get; set; }
    }
}
