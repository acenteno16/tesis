using AutoMapper;
using LayerBusiness.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Models.ViewModels;

namespace Web.Controllers;

[Authorize(Roles = "1")]
public class AuditoriaController : Controller
{
    private readonly IAuditoriaService _auditoriaService;
    private readonly IMapper _mapper;

    public AuditoriaController(IAuditoriaService auditoriaService, IMapper mapper)
    {
        _auditoriaService = auditoriaService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Lista()
    {
        List<VMAuditoria> lista = _mapper.Map<List<VMAuditoria>>(await _auditoriaService.Listar());
        return StatusCode(StatusCodes.Status200OK, new { data = lista });
    }
}
