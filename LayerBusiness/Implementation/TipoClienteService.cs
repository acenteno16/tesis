using DocumentFormat.OpenXml.Office2010.Excel;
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
    public class TipoClienteService : ITipoClienteService
    {
        private readonly IGenericRepository<TipoCliente> _tipoClienteRepository;
        
        public TipoClienteService(IGenericRepository<TipoCliente> tipoClienteRepository)
        {
            _tipoClienteRepository = tipoClienteRepository;
        }

        public async Task<bool> EditarTipoCliente(TipoCliente tipoCliente)
        {
            bool response = await _tipoClienteRepository.Update(tipoCliente);
            return !response ? false : true;
        }

        public async Task<bool> EliminarTipoCliente(int id)
        {
            var searchTipoCliente = await _tipoClienteRepository.Get(t => t.Id == id);

            if (searchTipoCliente == null) return false;
            
            searchTipoCliente.Activo = false;

            bool response = await _tipoClienteRepository.Update(searchTipoCliente);
            return !response ? false : true;
        }

        public async Task<TipoCliente> GuardarTipoCliente(TipoCliente tipoCliente)
        {
            var response = await _tipoClienteRepository.Create(tipoCliente);
            return response != null ? response : null;
        }

        public async Task<List<TipoCliente>> ListarTipoCliente()
        {
            var response = await _tipoClienteRepository.Consult(tc => tc.Activo);
            return response.ToList();
        }

        public async Task<TipoCliente> ObtenerTipoCliente(int id)
        {
            var response = await _tipoClienteRepository.Consult(c => c.Id == id && c.Activo);
            return response.FirstOrDefault();
        }

        public async Task<TipoCliente> ObtenerTipoClientePorNombre(string nombre)
        {
            var response = await _tipoClienteRepository.Consult(c => c.Nombre.Equals(nombre) && c.Activo);
            return response.FirstOrDefault();
        }
    }
}
