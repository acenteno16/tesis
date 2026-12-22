using AutoMapper;
using LayerBusiness.Implementation;
using LayerBusiness.Interface;
using LayerEntity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Web.Models.ViewModels;
using Web.Utilities.Response;
using Web.Utilities.Extensions;

namespace Web.Controllers
{
    [Authorize]
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;
        private readonly ITipoClienteService _ipoClienteService;
        private readonly IMapper _mapper;
        private readonly IAuditoriaService _auditoriaService;

        public ClientesController(IClienteService clienteService, IMapper mapper, ITipoClienteService ipoClienteService, IAuditoriaService auditoriaService)
        {
            _clienteService = clienteService;
            _mapper = mapper;
            _ipoClienteService = ipoClienteService;
            _auditoriaService = auditoriaService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> FindCliente(string busqueda)
        {
            List<VMCliente> vmListaProducto = _mapper.Map<List<VMCliente>>(await _clienteService.ObtenerClientePorNombre(busqueda));
            return StatusCode(StatusCodes.Status200OK, vmListaProducto);
        }

        [HttpGet]
        public async Task<IActionResult> ListCliente()
        {
            List<VMCliente> vmListTipoCliente = _mapper.Map<List<VMCliente>>(await _clienteService.ListarCliente());//convietriendo la lista de roles a VM
            return StatusCode(StatusCodes.Status200OK, new { data = vmListTipoCliente });
        }

        [HttpPost]
        public async Task<IActionResult> CreateCliente([FromForm] string modelo) {
            GenericResponse<VMCliente> gResponse = new GenericResponse<VMCliente>();
            try
            {
                VMCliente? cliente = JsonConvert.DeserializeObject<VMCliente>(modelo);
                Cliente cliente_creado = await _clienteService.GuardarCliente(_mapper.Map<Cliente>(cliente));
                VMCliente vmCliente = _mapper.Map<VMCliente>(cliente_creado);
                gResponse.Estado = true;
                gResponse.objeto = vmCliente;

                await _auditoriaService.Registrar(User.ObtenerIdUsuario(), "Crear", "Cliente", cliente_creado.Id.ToString(), $"Cliente '{cliente_creado.Nombre}' creado");
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCliente([FromForm] string modelo)
        {
            GenericResponse<VMCliente> gResponse = new GenericResponse<VMCliente>();
            try
            {

                VMCliente? cliente = JsonConvert.DeserializeObject<VMCliente>(modelo);
                if (cliente.Id <= 0)
                {
                    gResponse.Estado = false;
                    gResponse.Mensaje = "El id del tipo cliente es requerido";
                    return StatusCode(StatusCodes.Status400BadRequest, gResponse);
                }

                var cliente_encontrado = await _clienteService.ObtenerCliente(cliente.Id);
                cliente_encontrado.Id = cliente.Id;
                cliente_encontrado.Nombre = cliente.Nombre;
                
                var searchTipoCliente = await _ipoClienteService.ObtenerTipoClientePorNombre(cliente.TipoCliente);
                cliente_encontrado.TipoCliente = searchTipoCliente;
                
                cliente_encontrado.Activo = cliente.Activo;
                cliente_encontrado.Documento = cliente.Documento;
                cliente_encontrado.FechaRegistro = (DateTime)cliente?.FechaRegistro;
                cliente_encontrado.Direccion = cliente.Direccion;
                cliente_encontrado.Correo = cliente.Correo;
                cliente_encontrado.NumeroRuc = cliente.NumeroRuc;
                cliente_encontrado.Telefono = cliente.Telefono;

                var response = await _clienteService.EditarCliente(cliente_encontrado);
                if (!response)
                {
                    gResponse.Estado = false;
                    gResponse.Mensaje = "No se pudo editar el tipo cliente";
                    return StatusCode(StatusCodes.Status500InternalServerError, gResponse);
                }

                cliente = _mapper.Map<VMCliente>(cliente_encontrado);
                gResponse.Estado = true;
                gResponse.objeto = cliente;

                await _auditoriaService.Registrar(User.ObtenerIdUsuario(), "Editar", "Cliente", cliente_encontrado.Id.ToString(), $"Cliente '{cliente_encontrado.Nombre}' editado");
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }

        [HttpDelete]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            GenericResponse<string> gResponse = new GenericResponse<string>();
            try
            {
                Cliente cliente = await _clienteService.ObtenerCliente(id);
                gResponse.Estado = await _clienteService.EliminarCliente(id);

                if (gResponse.Estado)
                    await _auditoriaService.Registrar(User.ObtenerIdUsuario(), "Eliminar", "Cliente", id.ToString(), $"Cliente '{cliente?.Nombre}' eliminado");
            }
            catch (Exception ex)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = ex.Message;
            }
            return StatusCode(StatusCodes.Status200OK, gResponse);
        }
    }
}
