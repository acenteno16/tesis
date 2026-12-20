namespace LayerBusiness.Interface;

public interface ITwoFactorService
{
    string GenerarSecreto();

    string GenerarUriAutenticador(string secreto, string correo, string emisor);

    bool ValidarCodigo(string secreto, string codigo);
}
