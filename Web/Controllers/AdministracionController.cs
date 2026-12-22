using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using Web.Models.ViewModels;
using Web.Utilities.Response;
using LayerBusiness.Interface;
using LayerEntity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Web.Utilities.Extensions;

namespace Web.Controllers;

[Authorize]
public class AdministracionController : Controller
{
    private readonly IUsuarioService _usuarioService;
    private readonly IMapper _mapper;
    private readonly IRoleService _roleService;
    private readonly ITipoClienteService _tipoClienteService;

    private readonly INegocioService _negocioService;
    private readonly IAuditoriaService _auditoriaService;

    public AdministracionController(
        IUsuarioService usuarioService,
        IMapper mapper,
        IRoleService roleService,
        INegocioService negocioService,
        ITipoClienteService tipoClienteService,
        IAuditoriaService auditoriaService
    )
    {
        _usuarioService = usuarioService;
        _mapper=mapper;
        _roleService=roleService;
        _negocioService=negocioService;
        _tipoClienteService= tipoClienteService;
        _auditoriaService = auditoriaService;
    }


    #region Usuarios

    public IActionResult Usuarios()
    {
        return View();
    }


    [HttpGet]
    public async Task<IActionResult> ListRoles()
    {
        List<VMRol> vmListRoles = _mapper.Map<List<VMRol>>(await _roleService.List());//convietriendo la lista de roles a VM
        return StatusCode(StatusCodes.Status200OK, vmListRoles);
    }


    [HttpGet]
    public async Task<IActionResult> ListUsers()
    {
        List<VMUsuario> vmLisUsers = _mapper.Map<List<VMUsuario>>(await _usuarioService.List());//convietriendo la lista de usuarios a VM
        return StatusCode(StatusCodes.Status200OK, new { data=vmLisUsers});//objc de C#
    }



    [HttpPost]
    public async Task<IActionResult> CreateUsers([FromForm] IFormFile foto, [FromForm] string model)
    {
        GenericResponse<VMUsuario> gResponse= new GenericResponse<VMUsuario>();

        try
        {
            VMUsuario? vmUsuario = JsonConvert.DeserializeObject<VMUsuario>(model);

            string nombreFoto = "";
            Stream? fotoStream = null;

            if (foto != null)
            {
                string nombre_en_codigo=Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(foto.FileName);
                nombreFoto = string.Concat(nombre_en_codigo, extension);
                fotoStream = foto.OpenReadStream();
            }

            //esquema http o https
            string urlPlantillaCorreo = $"{this.Request.Scheme}://{this.Request.Host}/Plantilla/SendPass?correo=[correo]&clave=[clave]";


            Usuario usuario_creado = await _usuarioService.Create(_mapper.Map<Usuario>(vmUsuario), fotoStream, nombreFoto, urlPlantillaCorreo);


            vmUsuario=_mapper.Map<VMUsuario>(usuario_creado);
            gResponse.Estado = true;
            gResponse.objeto = vmUsuario;

            await _auditoriaService.Registrar(User.ObtenerIdUsuario(), "Crear", "Usuario", usuario_creado.IdUsuario.ToString(), $"Usuario '{usuario_creado.Nombre}' creado");
        }
        catch(Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje=ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }


    [HttpPut]
    public async Task<IActionResult> UpdateUsers([FromForm] IFormFile foto, [FromForm] string model)
    {
        GenericResponse<VMUsuario> gResponse = new GenericResponse<VMUsuario>();

        try
        {
            VMUsuario? vmUsuario = JsonConvert.DeserializeObject<VMUsuario>(model);

            string nombreFoto = "";
            Stream? fotoStream = null;

            if (foto != null)
            {
                string nombre_en_codigo = Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(foto.FileName);
                nombreFoto = string.Concat(nombre_en_codigo, extension);
                fotoStream = foto.OpenReadStream();
            }


            Usuario usuarii_editado = await _usuarioService.Update(_mapper.Map<Usuario>(vmUsuario), fotoStream, nombreFoto);


            vmUsuario = _mapper.Map<VMUsuario>(usuarii_editado);
            gResponse.Estado = true;
            gResponse.objeto = vmUsuario;

            await _auditoriaService.Registrar(User.ObtenerIdUsuario(), "Editar", "Usuario", usuarii_editado.IdUsuario.ToString(), $"Usuario '{usuarii_editado.Nombre}' editado");
        }
        catch (Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int idUsuario)
    {
        GenericResponse<string> gResponse = new GenericResponse<string>();

        try
        {
            Usuario usuario = await _usuarioService.GetById(idUsuario);
            gResponse.Estado = await _usuarioService.Delete(idUsuario);

            if (gResponse.Estado)
                await _auditoriaService.Registrar(User.ObtenerIdUsuario(), "Eliminar", "Usuario", idUsuario.ToString(), $"Usuario '{usuario?.Nombre}' eliminado");
        }
        catch (Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;

        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }


    [HttpPost]
    [Authorize(Roles = "1")]
    public async Task<IActionResult> Restablecer2FA(int idUsuario)
    {
        GenericResponse<bool> gResponse = new GenericResponse<bool>();

        try
        {
            gResponse.Estado = await _usuarioService.RestablecerAutenticador(idUsuario);
        }
        catch (Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;
        }

        return StatusCode(StatusCodes.Status200OK, gResponse);
    }






    public IActionResult PerfilUser()
    {
        return View();
    }


    [HttpGet]
    public async Task<IActionResult> ObtenerUsuario()
    {
        GenericResponse<VMUsuario> response = new();

        try
        {
            ClaimsPrincipal claimsUsuario = HttpContext.User;   

            string idUsuario=claimsUsuario.Claims.Where(c=>c.Type==ClaimTypes.NameIdentifier).Select(c=>c.Value).SingleOrDefault();

            VMUsuario usuario = _mapper.Map<VMUsuario>(await _usuarioService.GetById(Convert.ToInt32(idUsuario)));


            response.Estado = true;
            response.objeto=usuario;
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, response);
    }


    [HttpPost]
    public async Task<IActionResult> GuardarPerfil([FromBody] VMUsuario modelo)
    {
        GenericResponse<VMUsuario> response = new();

        try
        {
            ClaimsPrincipal claimsUsuario = HttpContext.User;

            string idUsuario = claimsUsuario.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Select(c => c.Value).SingleOrDefault();

            Usuario entidad = _mapper.Map<Usuario>(modelo);
            entidad.IdUsuario=int.Parse(idUsuario);

            bool resultado = await _usuarioService.SaveProfile(entidad);
            response.Estado = resultado;
            
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, response);
    }


    [HttpPost]
    public async Task<IActionResult> CambiarClave([FromBody] VMCambiarClave modelo)
    {
        GenericResponse<bool> response = new();

        try
        {
            ClaimsPrincipal claimsUsuario = HttpContext.User;

            string idUsuario = claimsUsuario.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Select(c => c.Value).SingleOrDefault();

            bool resultado = await _usuarioService.ChangePass(int.Parse(idUsuario),modelo.claveActual,modelo.claveNueva);

            response.Estado = resultado;
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, response);
    }

    #endregion


    #region Negocio
    public IActionResult Negocio()
    {
        return View();
    }


    [HttpGet]
    public async Task<IActionResult> GetNegocio()
    {
        GenericResponse<VMNegocio> gResponse = new GenericResponse<VMNegocio>();
        try
        {
            Negocio negocio_encontrado = await _negocioService.Get();
            VMNegocio vmNegocio = _mapper.Map<VMNegocio>(negocio_encontrado);
            gResponse.Estado = true;
            gResponse.objeto = vmNegocio;
        }
        catch(Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }


    [HttpPost]
    public async Task<IActionResult> SaveChangesNegocio([FromForm] IFormFile logo, [FromForm] string model)
    {
        GenericResponse<VMNegocio> gResponse = new GenericResponse<VMNegocio>();
        try
        {
            VMNegocio? vmNegocio = JsonConvert.DeserializeObject<VMNegocio>(model);
            string nombreLogo = "";
            Stream? logoStream = null;
            if (logo != null)
            {
                string nombre_en_codigo = Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(logo.FileName);
                nombreLogo = string.Concat(nombre_en_codigo, extension);
                logoStream = logo.OpenReadStream();
            }
            var negocio_editado = await _negocioService.SaveChanges(_mapper.Map<Negocio>(vmNegocio), logoStream, nombreLogo);
            vmNegocio = _mapper.Map<VMNegocio>(negocio_editado.Item1);
            bool isStorageLocal = negocio_editado.Item2;
            if (isStorageLocal) { 
                vmNegocio.UrlLogo = $"{this.Request.Scheme}://{this.Request.Host}{vmNegocio.UrlLogo}";
            }
            gResponse.Estado = true;
            gResponse.objeto = vmNegocio;
        }
        catch (Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }
    #endregion

    #region TipoCliente
    public IActionResult TipoCliente()
    { 
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ListTipoCliente()
    {
        List<VMTipoCliente> vmListTipoCliente = _mapper.Map<List<VMTipoCliente>>(await _tipoClienteService.ListarTipoCliente());//convietriendo la lista de roles a VM
        return StatusCode(StatusCodes.Status200OK, new { data = vmListTipoCliente });
    }

    [HttpPost]
    public async Task<IActionResult> CreateTipoCliente([FromForm] VMTipoCliente modelo)
    {
        GenericResponse<VMTipoCliente> gResponse = new GenericResponse<VMTipoCliente>();
        try
        {
            TipoCliente tipoCliente_creado = await _tipoClienteService.GuardarTipoCliente(_mapper.Map<TipoCliente>(modelo));
            VMTipoCliente vmTipoCliente = _mapper.Map<VMTipoCliente>(tipoCliente_creado);
            gResponse.Estado = true;
            gResponse.objeto = vmTipoCliente;
        }
        catch (Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }
    
    [HttpPut]
    public async Task<IActionResult> UpdateTipoCliente([FromForm] string modelo)
    {
        GenericResponse<VMTipoCliente> gResponse = new GenericResponse<VMTipoCliente>();
        try
        {

            VMTipoCliente? tipoCliente = JsonConvert.DeserializeObject<VMTipoCliente>(modelo);
            if (tipoCliente.Id <= 0)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = "El id del tipo cliente es requerido";
                return StatusCode(StatusCodes.Status400BadRequest, gResponse);
            }

            var tipoCliente_encontrado = await _tipoClienteService.ObtenerTipoCliente(tipoCliente.Id);
            tipoCliente_encontrado.Nombre = tipoCliente.Nombre;
            tipoCliente_encontrado.Descripcion = tipoCliente.Descripcion;
            var response  = await _tipoClienteService.EditarTipoCliente(tipoCliente_encontrado);
            if(!response)
            {
                gResponse.Estado = false;
                gResponse.Mensaje = "No se pudo editar el tipo cliente";
                return StatusCode(StatusCodes.Status500InternalServerError, gResponse);
            }

            tipoCliente = _mapper.Map<VMTipoCliente>(tipoCliente_encontrado);
            gResponse.Estado = true;
            gResponse.objeto = tipoCliente;
        }
        catch (Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteTipoCliente(int id)
    {
        GenericResponse<string> gResponse = new GenericResponse<string>();
        try
        {
            gResponse.Estado = await _tipoClienteService.EliminarTipoCliente(id);
        }
        catch (Exception ex)
        {
            gResponse.Estado = false;
            gResponse.Mensaje = ex.Message;
        }
        return StatusCode(StatusCodes.Status200OK, gResponse);
    }

    #endregion
}

