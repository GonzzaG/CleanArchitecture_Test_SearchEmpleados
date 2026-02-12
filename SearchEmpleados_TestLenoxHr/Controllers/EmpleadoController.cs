using Microsoft.AspNetCore.Mvc;
using SearchEmpleados_Application.Empleados.DTOs;
using SearchEmpleados_Application.Empleados.Services;

namespace SearchEmpleados_TestLenoxHr.Controllers
{
    [ApiController]
    [Route("v1/empleados")]
    public class EmpleadoController : Controller
    {
        private readonly ILogger<EmpleadoController> _logger;
        private readonly IEmpleadoService _empleadoService;

        public EmpleadoController(IEmpleadoService empleadoService, ILogger<EmpleadoController> logger)
        {
            _logger = logger;
            _empleadoService = empleadoService;
        }

        /// <summary>
        /// Busqueda filtrada de empleados
        /// </summary>
        /// <param name="filtro"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SearchFilteredEmpleados([FromQuery] EmpleadoSearchFilterRequest filtro)
        {
            var result = await _empleadoService.GetEmpleadosAsync(filtro);

            return Ok(result);
        }
    }
}
