namespace CouriermaxApi.Models
{
    public class SolicitudCrearEnvio
    {
        public string NombreRemitente { get; set; }
        public string TelefonoRemitente { get; set; }
        public string DireccionRecogida { get; set; }

        public string NombreDestinatario { get; set; }
        public string TelefonoDestinatario { get; set; }
        public string DireccionEntrega { get; set; }

        public double PesoKg { get; set; }
        public double LargoCm { get; set; }
        public double AnchoCm { get; set; }
        public double AltoCm { get; set; }
        public TipoPaquete TipoPaquete { get; set; }

        public TipoServicio TipoServicio { get; set; }
        public string CiudadOrigen { get; set; }
        public string CiudadDestino { get; set; }
    }
}
