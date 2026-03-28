using LayerBusiness.Interface;
using LayerDataBase.Interface;
using LayerEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Implementation
{
    public class ClienteService : IClienteService
    {
        private readonly IGenericRepository<Cliente> _clienteRepository;
        private readonly IGenericRepository<TipoCliente> _tipoClienteRepository;

        public ClienteService(IGenericRepository<Cliente> clienteRepository, IGenericRepository<TipoCliente> tipoClienteRepository)
        {
            _clienteRepository = clienteRepository;
            _tipoClienteRepository = tipoClienteRepository;
        }

        public async Task<bool> AsignarTipoCliente(Cliente cliente, TipoCliente tipoCliente)
        {
            var searClient = await _clienteRepository.Get( c => c.Id == cliente.Id);
            if (searClient == null)return false;
            searClient.IdTipoCliente = tipoCliente.Id;
            bool response = await _clienteRepository.Update(cliente);
            return !response ? false : true;
        }

        public async Task<bool> EditarCliente(Cliente tipoCliente)
        {
            bool response = await _clienteRepository.Update(tipoCliente);
            return !response ? false : true;
        }

        public async Task<bool> EliminarCliente(int id)
        {
            var searchTipoCliente = await _clienteRepository.Get(t => t.Id == id);

            if (searchTipoCliente == null) return false;

            searchTipoCliente.Activo = false;

            bool response = await _clienteRepository.Update(searchTipoCliente);
            return !response ? false : true;
        }

        public async Task<Cliente> GuardarCliente(Cliente cliente)
        {
            cliente.FechaRegistro = DateTime.Now;
            var searchTipoCliente = await _tipoClienteRepository.Get(t => t.Nombre.Equals(cliente.TipoCliente.Nombre));
            cliente.TipoCliente = searchTipoCliente != null ? searchTipoCliente : new TipoCliente();
            var response = await _clienteRepository.Create(cliente);
            return response != null ? response : null;
        }

        public async Task<List<Cliente>> ListarCliente()
        {
            var clientes = await _clienteRepository.Consult();
            var tipos = await _tipoClienteRepository.Consult();

            var response = System.Linq.Queryable.Join<Cliente, TipoCliente, int, Cliente>(
                    clientes,
                    tipos,
                    cliente => cliente.IdTipoCliente,
                    tipoCliente => tipoCliente.Id,
                    (cliente, tipoCliente) => new Cliente
                    {
                        Id = cliente.Id,
                        Nombre = cliente.Nombre,
                        Documento = cliente.Documento,
                        NumeroRuc = cliente.NumeroRuc,
                        Correo = cliente.Correo,
                        Telefono = cliente.Telefono,
                        Direccion = cliente.Direccion,
                        FechaRegistro = cliente.FechaRegistro,
                        Activo = cliente.Activo,
                        IdTipoCliente = cliente.IdTipoCliente,
                        TipoCliente = tipoCliente
                    }
                )
                .Where(c=> c.Activo);

            return response.ToList();
        }

        public async Task<Cliente> ObtenerCliente(int id)
        {
            var response = await _clienteRepository.Consult(c => c.Id == id && c.Activo);
            return response.FirstOrDefault();
        }

        public async Task<List<Cliente>> ObtenerClientePorNombre(string nombre)
        {
            var response = await _clienteRepository.Consult(c => 
                c.Activo &&
                string.Concat(c.Nombre, c.Documento).Contains(nombre)
            );
            return response.ToList();
        }
    }
}
