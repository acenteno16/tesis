using System.Security.Claims;

namespace Web.Utilities.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int ObtenerIdUsuario(this ClaimsPrincipal usuario)
    {
        string? id = usuario.Claims
            .Where(c => c.Type == ClaimTypes.NameIdentifier)
            .Select(c => c.Value)
            .SingleOrDefault();

        return int.TryParse(id, out int resultado) ? resultado : 0;
    }
}
