using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerEntity
{
    public class Cliente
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
        public TipoCliente TipoCliente { get; set; }
        public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
    }
}
