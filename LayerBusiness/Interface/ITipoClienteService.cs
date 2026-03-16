using LayerEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Interface
{
    public interface ITipoClienteService
    {
        public Task<List<TipoCliente>> ListarTipoCliente();
        public Task<TipoCliente> ObtenerTipoCliente(int id);
        public Task<TipoCliente> ObtenerTipoClientePorNombre(string nombre);
        public Task<TipoCliente> GuardarTipoCliente(TipoCliente tipoCliente);
        public Task<bool> EditarTipoCliente(TipoCliente tipoCliente);
        public Task<bool> EliminarTipoCliente(int id);
    }
}
