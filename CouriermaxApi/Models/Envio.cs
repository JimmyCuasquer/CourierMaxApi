namespace CouriermaxApi.Models
{
    public class Envio
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("n")[..12];
        public string CodigoRastreo { get; set; }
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

        public EstadoEnvio Estado { get; set; } = EstadoEnvio.CREADO;
        public decimal TarifaTotal { get; set; }
        public string? IdConductorAsignado { get; set; }

        public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
        public DateTime? AsignadoEl { get; set; }
        public DateTime? EntregadoEl { get; set; }

        public List<HistorialEstado> Historial { get; set; } = new();

        public double VolumenM3 => (LargoCm * AnchoCm * AltoCm) / 1000000.0;
    }
}
