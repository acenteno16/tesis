using AutoMapper;
using LayerBusiness.Interface;
using LayerEntity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Models.ViewModels;
using Web.Utilities.Response;

namespace Web.Controllers
{
    [Authorize]
    public class CotizacionController : Controller
    {

        private readonly ICotizacionService _cotizacionService;
        private readonly IMapper _mapper;

        public CotizacionController(ICotizacionService cotizacionService, IMapper mapper)
        {
            _cotizacionService = cotizacionService;
            _mapper = mapper;
        }

        public IActionResult Cotizacion()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> GenerarCotizacion([FromBody] VMVenta VMVenta)
        {
            GenericResponse<Venta> response = new GenericResponse<Venta>();
            try
            {
                Venta venta = _mapper.Map<Venta>(VMVenta);
                var result = await _cotizacionService.GenerateCotizacionStreamAsync(venta);

                 return File(
                    result,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "reporte.xlsx"
                );
            }
            catch (Exception ex)
            {
                response.Estado = false;
                response.Mensaje = ex.Message;   
            }
            return StatusCode(StatusCodes.Status200OK, response);
        }
    }
}
