namespace Web.Models.ViewModels
{
    public class VMAutenticador2FA
    {
        public int IdUsuario { get; set; }

        public string? Correo { get; set; }

        public bool RequiereConfiguracion { get; set; }

        public string? UrlQR { get; set; }

        public string? Secreto { get; set; }

        public string? Codigo { get; set; }

        public bool MantenerSesion { get; set; }
    }
}
