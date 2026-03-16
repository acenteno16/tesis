using LayerEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Interface
{
    public interface IClienteService
    {
        public Task<List<Cliente>> ListarCliente();
        public Task<Cliente> ObtenerCliente(int id);
        public Task<List<Cliente>> ObtenerClientePorNombre(string nombre);
        public Task<Cliente> GuardarCliente(Cliente tipoCliente);
        public Task<bool> EditarCliente(Cliente tipoCliente);
        public Task<bool> EliminarCliente(int id);
        public Task<bool> AsignarTipoCliente(Cliente cliente, TipoCliente tipoCliente);
    }
}
