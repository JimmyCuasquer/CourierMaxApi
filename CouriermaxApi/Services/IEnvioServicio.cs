using CouriermaxApi.Models;

namespace CouriermaxApi.Services
{
    public interface IEnvioServicio
    {
        Envio CrearEnvio(SolicitudCrearEnvio solicitud, out string mensajeError);
        bool AsignarConductor(string idEnvio, string idConductor, string idUsuario, out string mensajeError);
        bool CambiarEstado(string idEnvio, EstadoEnvio estadoNuevo, string idUsuario, string? motivo, out string mensajeError);
        List<Envio> ObtenerEnviosAtrasados(DateTime fechaInicio, DateTime fechaFin);
        object ObtenerMetricasConductor(string idConductor);
        List<Envio> ObtenerTodosLosEnvios();
    }
}
