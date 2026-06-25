using System.Net;
using System.Text.Json;

namespace CouriermaxApi.Middlewar
{
    public class ManejadorErroresMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ManejadorErroresMiddleware> _logger;

        public ManejadorErroresMiddleware(RequestDelegate next, ILogger<ManejadorErroresMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext contextoHttp)
        {
            try
            {
                await _next(contextoHttp);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error no controlado en la API de CourierMax: {Mensaje}", ex.Message);

                await ManejarExcepcionAsync(contextoHttp, ex);
            }
        }

        private static Task ManejarExcepcionAsync(HttpContext contexto, Exception excepcion)
        {
            string jsonResultado;
            try
            {
                contexto.Response.ContentType = "application/json";
                contexto.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var respuestaError = new
                {
                    codigo = contexto.Response.StatusCode,
                    mensaje = "Ocurrió un error interno en el servidor de CourierMax. Por favor, intente más tarde.",
                    detalle = excepcion.Message
                };

                jsonResultado = JsonSerializer.Serialize(respuestaError);
            }
            catch (Exception)
            {

                throw;
            }
           
            return contexto.Response.WriteAsync(jsonResultado);
        }
    }
}
