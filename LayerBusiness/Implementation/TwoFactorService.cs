using OtpNet;
using LayerBusiness.Interface;

namespace LayerBusiness.Implementation;

public class TwoFactorService : ITwoFactorService
{
    public string GenerarSecreto()
    {
        byte[] key = KeyGeneration.GenerateRandomKey(20);
        return Base32Encoding.ToString(key);
    }

    public string GenerarUriAutenticador(string secreto, string correo, string emisor)
    {
        string label = Uri.EscapeDataString($"{emisor}:{correo}");
        string emisorCodificado = Uri.EscapeDataString(emisor);
        return $"otpauth://totp/{label}?secret={secreto}&issuer={emisorCodificado}";
    }

    public bool ValidarCodigo(string secreto, string codigo)
    {
        if (string.IsNullOrWhiteSpace(secreto) || string.IsNullOrWhiteSpace(codigo))
            return false;

        try
        {
            Totp totp = new Totp(Base32Encoding.ToBytes(secreto));
            long timeStepMatched;
            return totp.VerifyTotp(codigo.Trim(), out timeStepMatched, new VerificationWindow(previous: 1, future: 1));
        }
        catch
        {
            return false;
        }
    }
}
