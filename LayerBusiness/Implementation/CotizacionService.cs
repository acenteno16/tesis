using LayerBusiness.Interface;
using LayerBusiness.Utils;
using LayerDataBase.Interface;
using LayerEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerBusiness.Implementation
{
    public class CotizacionService : ICotizacionService
    {
        private readonly IGenericRepository<Venta> _ventaRepository;
        private readonly IGenericRepository<Negocio> _negocioRepository;
        private readonly IGenericRepository<Configuracion> _configuracionRepository; 
        private readonly IGenericRepository<Cliente> _clienteRepository;

        public CotizacionService(
            IGenericRepository<Venta> ventaRepository,
            IGenericRepository<Negocio> negocioRepository,
            IGenericRepository<Configuracion> configuracionRepository,
            IGenericRepository<Cliente> clieteRepository
        )
        {
            _ventaRepository = ventaRepository;
            _negocioRepository = negocioRepository;
            _configuracionRepository = configuracionRepository;
            _clienteRepository = clieteRepository;
        }

        public async Task<Stream> GenerateCotizacionStreamAsync(Venta venta)
        {
            try
            {
                if (venta == null)
                { 
                    throw new TaskCanceledException("La venta no puede ser nula.");
                }

                Negocio negocio = (await _negocioRepository.Consult())
                    .FirstOrDefault() ?? throw new TaskCanceledException("No se encontró información del negocio.");

                string plantillaPath = (await _configuracionRepository.Consult())
                    .FirstOrDefault(c => c.Propiedad == "pathLocalStorage")?.Valor 
                    ?? throw new TaskCanceledException("No se encontró la configuración de la plantilla de cotización.");

                Cliente cliente = await _clienteRepository.Get(v => venta.IdCliente == v.Id) 
                    ?? throw new TaskCanceledException("No se encontró información del cliente asociado a la cotización.");

                //foreach (var detalle in venta.DetalleVenta)
                //{
                    
                //}

                negocio.UrlLogo = negocio.UrlLogo.Replace("/images", plantillaPath);

                var report = QuotationReportBuilder.Build(venta, negocio, cliente);

                var stream = new MemoryStream();
                report.SaveAs(stream);
                stream.Position = 0; // Reiniciar la posición del stream para su lectura posterior
                
                return stream;
            }
            catch {
                throw;
            }
        }
    }
}
