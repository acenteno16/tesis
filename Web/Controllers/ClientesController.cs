using AutoMapper;
using LayerBusiness.Implementation;
using LayerBusiness.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Models.ViewModels;

namespace Web.Controllers
{
    [Authorize]
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;
        private readonly IMapper _mapper;

        public ClientesController(IClienteService clienteService, IMapper mapper)
        {
            _clienteService = clienteService;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListCliente()
        {
            List<VMCliente> vmListTipoCliente = _mapper.Map<List<VMCliente>>(await _clienteService.ListarCliente());//convietriendo la lista de roles a VM
            return StatusCode(StatusCodes.Status200OK, new { data = vmListTipoCliente });
        }
    }
}
