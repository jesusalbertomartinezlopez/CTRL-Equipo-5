using Microsoft.AspNetCore.Mvc;

namespace Frutas.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            // Endpoint simple para integración con Prometheus. En implementación completa
            // se expondrían métricas reales (counters, histograms) usando OpenTelemetry or prometheus-net.
            return Ok(new { Status = "ok", Timestamp = System.DateTime.UtcNow });
        }
    }
}
