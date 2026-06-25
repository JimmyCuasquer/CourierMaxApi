using CouriermaxApi.Services;
using CouriermaxApi.Models;
using Microsoft.AspNetCore.Mvc;
namespace CouriermaxApi.Controllers
{
    [ApiController]
    public class ConductoresControlador : ControllerBase
    {
        private readonly IEnvioServicio _envioServicio;

        public ConductoresControlador(IEnvioServicio envioServicio)
        {
            _envioServicio = envioServicio;
        }

        [HttpGet("{id}/metricasConductor")]
        public IActionResult ObtenerMetricas(string id)
        {
            object metricas;
            try
            {
                metricas = _envioServicio.ObtenerMetricasConductor(id);
            }
            catch (Exception)
            {
                throw;
            }
            
            return Ok(metricas);
        }
    }
}