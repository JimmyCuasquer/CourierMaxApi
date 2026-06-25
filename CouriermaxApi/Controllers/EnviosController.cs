using CouriermaxApi.Models;
using CouriermaxApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CouriermaxApi.Controllers
{
    [ApiController]
    
    public class EnviosControlador : ControllerBase
    {
        private readonly IEnvioServicio _envioServicio;

        public EnviosControlador(IEnvioServicio envioServicio)
        {
            _envioServicio = envioServicio;
        }

        [HttpPost("api/v1/crearEnvio")]
        public IActionResult Crear([FromBody] SolicitudCrearEnvio solicitud)
        {
            Envio resultado;
            try
            {
                resultado = _envioServicio.CrearEnvio(solicitud, out string mensajeError);

                if (resultado == null)
                {
                    return BadRequest(new { mensaje = mensajeError });
                }
            }
            catch (Exception)
            {
                throw;
            }
            

            return CreatedAtAction(nameof(Crear), new { id = resultado.Id }, resultado);
        }

        [HttpPatch("{id}/asignarConductor")]
        public IActionResult Asignar(string id, [FromBody] SolicitudAsignacion solicitud)
        {
            try
            {
                if (!_envioServicio.AsignarConductor(id, solicitud.IdConductor, solicitud.IdUsuario, out string error))
                {
                    return BadRequest(new { mensaje = error });
                }
            }
            catch (Exception)
            {
                throw;
            }
            return Ok(new { mensaje = "Conductor asignado exitosamente aplicando balanceo y control de capacidad real." });
        }

        [HttpPatch("{id}/cambiarEstadoEnvio")]
        public IActionResult ActualizarEstado(string id, [FromBody] SolicitudActualizarEstado solicitud)
        {
            try
            {
                if (!_envioServicio.CambiarEstado(id, solicitud.EstadoNuevo, solicitud.IdUsuario, solicitud.Motivo, out string error))
                {
                    return BadRequest(new { mensaje = error });
                }
            }
            catch (Exception)
            {
                throw;
            }
            return Ok(new { mensaje = "Estado del envío actualizado correctamente en el historial." });
        }

        [HttpGet("enviosAtrasados")]
        public IActionResult ObtenerAtrasados([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
        {
            List<Envio> resultado;
            try
            {
                resultado = _envioServicio.ObtenerEnviosAtrasados(fechaInicio, fechaFin);
            }
            catch (Exception)
            {
                throw;
            }
            return Ok(resultado);
        }
        [HttpGet("consultarEnvios")]
        public IActionResult ObtenerTodos([FromQuery] string? codigoRastreo)
        {
            List<Envio> todosLosEnvios;
            Envio? envioEspecifico;
            try
            {
                todosLosEnvios = _envioServicio.ObtenerTodosLosEnvios();

                if (!string.IsNullOrWhiteSpace(codigoRastreo))
                {
                    envioEspecifico = todosLosEnvios
                        .FirstOrDefault(e => e.CodigoRastreo.Equals(codigoRastreo.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (envioEspecifico == null)
                    {
                        return NotFound(new { mensaje = $"No se encontró ningún envío con el código de rastreo {codigoRastreo}" });
                    }
                    return Ok(envioEspecifico);
                }
            }
            catch (Exception)
            {
                throw;
            }  
            return Ok(todosLosEnvios);
        }
    }

    public record SolicitudAsignacion(string IdConductor, string IdUsuario);
    public record SolicitudActualizarEstado(EstadoEnvio EstadoNuevo, string IdUsuario, string? Motivo);
}
