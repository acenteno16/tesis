using Microsoft.AspNetCore.Mvc;
using Web.Models.ViewModels;
using LayerBusiness.Interface;
using LayerEntity;

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using QRCoder;

namespace Web.Controllers;

public class LoginController : Controller
{
    private readonly IUsuarioService _usuarioService;
    private readonly ITwoFactorService _twoFactorService;

    private const string EmisorAutenticador = "SistemaWebVentas";

    public LoginController(IUsuarioService usuarioService, ITwoFactorService twoFactorService)
    {
        _usuarioService = usuarioService;
        _twoFactorService = twoFactorService;
    }

    public IActionResult Acceso()
    {
        ClaimsPrincipal claimsUser = HttpContext.User;

        if (claimsUser.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View();
    }


    public IActionResult RestablecerClave()
    {
        return View();
    }



    [HttpPost]
    public async Task<IActionResult> Acceso(VMUsuarioLogin modelo)
    {
        Usuario usuario_encontrado = await _usuarioService.GetByCredentials(modelo.Correo, modelo.Clave);
        if (usuario_encontrado == null)
        {
            ViewData["Mensaje"] = "Usuario o contraseña incorrectos";
            return View();
        }

        // Si el usuario aún no tiene secreto del autenticador, lo generamos (enrolamiento inicial)
        if (string.IsNullOrEmpty(usuario_encontrado.SecretoAutenticador))
        {
            string secreto = _twoFactorService.GenerarSecreto();
            await _usuarioService.GuardarSecretoAutenticador(usuario_encontrado.IdUsuario, secreto);
        }

        // Guardamos temporalmente quién está pendiente de verificar el segundo factor
        TempData["IdUsuario2FA"] = usuario_encontrado.IdUsuario.ToString();
        TempData["MantenerSesion"] = modelo.MantenerSesion ? "1" : "0";

        return RedirectToAction("Verificar2FA", "Login");
    }


    [HttpGet]
    public async Task<IActionResult> Verificar2FA()
    {
        if (!ObtenerIdUsuarioPendiente(out int idUsuario))
            return RedirectToAction("Acceso", "Login");

        Usuario usuario = await _usuarioService.GetById(idUsuario);
        if (usuario == null)
            return RedirectToAction("Acceso", "Login");

        VMAutenticador2FA modelo = await ConstruirModelo2FA(usuario);
        return View(modelo);
    }


    [HttpPost]
    public async Task<IActionResult> Verificar2FA(VMAutenticador2FA modelo)
    {
        if (!ObtenerIdUsuarioPendiente(out int idUsuario))
            return RedirectToAction("Acceso", "Login");

        Usuario usuario = await _usuarioService.GetById(idUsuario);
        if (usuario == null)
            return RedirectToAction("Acceso", "Login");

        if (!_twoFactorService.ValidarCodigo(usuario.SecretoAutenticador, modelo.Codigo))
        {
            ViewData["Mensaje"] = "El código es incorrecto o ha expirado. Inténtalo de nuevo.";
            VMAutenticador2FA modeloError = await ConstruirModelo2FA(usuario);
            return View(modeloError);
        }

        // Primer código válido: se confirma la configuración del autenticador
        if (usuario.AutenticadorConfigurado != true)
        {
            await _usuarioService.ConfirmarAutenticador(usuario.IdUsuario);
        }

        bool mantenerSesion = (TempData.Peek("MantenerSesion") as string) == "1";

        List<Claim> listClaimsUsuario = new()
        {
            new Claim(ClaimTypes.Name, usuario.Nombre ?? string.Empty),
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Role, usuario.IdRol?.ToString() ?? string.Empty),
            new Claim("UrlFoto", usuario.UrlFoto ?? string.Empty)
        };

        ClaimsIdentity claimsIdentity = new(listClaimsUsuario, CookieAuthenticationDefaults.AuthenticationScheme);
        AuthenticationProperties properties = new()
        {
            AllowRefresh = true,
            IsPersistent = mantenerSesion
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity), properties);

        TempData.Remove("IdUsuario2FA");
        TempData.Remove("MantenerSesion");

        return RedirectToAction("Index", "Dashboard");
    }


    private bool ObtenerIdUsuarioPendiente(out int idUsuario)
    {
        idUsuario = 0;
        string? idRaw = TempData.Peek("IdUsuario2FA") as string;
        return !string.IsNullOrEmpty(idRaw) && int.TryParse(idRaw, out idUsuario);
    }


    private async Task<VMAutenticador2FA> ConstruirModelo2FA(Usuario usuario)
    {
        bool mantenerSesion = (TempData.Peek("MantenerSesion") as string) == "1";

        VMAutenticador2FA modelo = new()
        {
            IdUsuario = usuario.IdUsuario,
            Correo = usuario.Correo,
            RequiereConfiguracion = usuario.AutenticadorConfigurado != true,
            Secreto = usuario.SecretoAutenticador,
            MantenerSesion = mantenerSesion
        };

        if (modelo.RequiereConfiguracion && !string.IsNullOrEmpty(usuario.SecretoAutenticador))
        {
            string uriAutenticador = _twoFactorService.GenerarUriAutenticador(usuario.SecretoAutenticador, usuario.Correo, EmisorAutenticador);
            modelo.UrlQR = GenerarQrBase64(uriAutenticador);
        }

        return modelo;
    }


    private string GenerarQrBase64(string contenido)
    {
        QRCodeGenerator generador = new QRCodeGenerator();
        QRCodeData datosQr = generador.CreateQrCode(contenido, QRCodeGenerator.ECCLevel.Q);
        PngByteQRCode qrPng = new PngByteQRCode(datosQr);
        byte[] png = qrPng.GetGraphic(20);
        return $"data:image/png;base64,{Convert.ToBase64String(png)}";
    }


    [HttpPost]
    public async Task<IActionResult> RestablecerClave( VMUsuarioLogin modelo)
    {
        try
        {
            string urlPlantillaCorreo = $"{this.Request.Scheme}://{this.Request.Host}/Plantilla/RestorePass?clave=[clave]";
            bool resultado = await _usuarioService.RestorePass(modelo.Correo, urlPlantillaCorreo);

            if (resultado)
            {
                ViewData["Mensaje"] = "Listo, su clave fue restablecida.Revice Su Correo";
                ViewData["MensajeError"] = null;
            }
            else
            {
                ViewData["MensajeError"] = "Tenemos Problemas porfavor intentelo otra vez mas tarde";
                ViewData["Mensaje"] = null;
            }
        }
        catch (Exception ex) {
            ViewData["MensajeError"]=ex.Message;
            ViewData["Mensaje"] = null;
        }
        return View();
    }

    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);//terminando la sesion
        return RedirectToAction("Acceso", "Login");
    }
}
