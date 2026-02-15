using Microsoft.AspNetCore.Mvc;
using PatentValidator.API.Models;
using PatentValidator.API.Services;

namespace PatentValidator.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatentsController : ControllerBase
    {
        private readonly IPatentService _patentService;
        private readonly ILogger<PatentsController> _logger;

        public PatentsController(
            IPatentService patentService,
            ILogger<PatentsController> logger)
        {
            _patentService = patentService;
            _logger = logger;
        }

        /// <summary>
        /// Valida si una invención es innovadora o si ya existe una patente similar
        /// </summary>
        /// <param name="request">Información de la invención a validar</param>
        /// <returns>Resultado del análisis con score de innovación y patentes similares</returns>
        [HttpPost("validate")]
        [ProducesResponseType(typeof(PatentValidationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PatentValidationResponse>> ValidatePatent(
            [FromBody] PatentValidationRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _logger.LogInformation($"Received patent validation request for: {request.Title}");

                var result = await _patentService.ValidatePatentAsync(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing patent validation request");
                return StatusCode(500, new
                {
                    error = "Error al procesar la solicitud",
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow,
                service = "Patent Validator API"
            });
        }


        [HttpGet("year")]
        //retornar las patentes regristradas en el año solicitado, el año se recibe como query parameter y muestra la fecha de registro de cada patente en el formato "YYYY-MM-DD"
        public IActionResult GetPatentYear(int year)
        {
            return Ok(new
            {
                year = year,
                patents = new[]
                {
                    new { title = "Patente A", registrationDate = $"{year}-01-15" },
                    new { title = "Patente B", registrationDate = $"{year}-06-30" },
                    new { title = "Patente C", registrationDate = $"{year}-11-05" }
                }
            });
        }

        /// <summary>
        /// Endpoint de prueba para verificar la configuración
        /// </summary>
        [HttpGet("config-status")]
        public IActionResult GetConfigStatus()
        {
            return Ok(new
            {
                status = "API configurada correctamente",
                endpoints = new
                {
                    validate = "/api/patents/validate",
                    health = "/api/patents/health",
                    year = "/api/patents/patent-year",
                },
                version = "1.0.0"
            });
        }
    }
}
