namespace CouriermaxApi.Models
{
    public class HistorialEstado
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public EstadoEnvio EstadoAnterior { get; set; }
        public EstadoEnvio EstadoNuevo { get; set; }
        public DateTime CambiadoEl { get; set; } = DateTime.UtcNow;
        public string? Motivo { get; set; }
        public string IdUsuarioCambio { get; set; }
    }
}
