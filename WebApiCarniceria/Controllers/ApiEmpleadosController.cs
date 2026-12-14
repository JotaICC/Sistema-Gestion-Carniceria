
using AccesoDatosCarniceria.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ModeloCarniceria;
using System.Globalization;

namespace WebApiCarniceria.Controllers
{
    // Controlador encargado de gestionar los empleados.
    [ApiController]
    [Route("api/empleados")]
    public class ApiEmpleadosController : ControllerBase
    {
        private readonly IEmpleadoRep _empleadoRep;

        // Recibe el repositorio mediante inyección de dependencias.
        public ApiEmpleadosController(IEmpleadoRep empleadoRep)
        {
            _empleadoRep = empleadoRep;
        }

        // GET: api/empleados
        // Obtiene todos los empleados registrados.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> ObtenerTodo()
        {
            var empleados = await _empleadoRep.ObtenerTodosAsync();

            return Ok(empleados);
        }

        // GET: api/empleados/{id}
        // Consulta un empleado por su identificador.
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Empleado>> ObtenerId(Guid id)
        {
            var empleado = await _empleadoRep.ObtenerPorIdAsync(id);

            if (empleado == null)
                return NotFound("No se encontró el empleado.");

            return Ok(empleado);
        }

        // GET: api/empleados/buscar?termino=Carlos
        // Busca empleados por sus diferentes datos.
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Empleado>>> Buscar(
            [FromQuery] string? termino)
        {
            var empleados = await _empleadoRep.ObtenerTodosAsync();

            if (string.IsNullOrWhiteSpace(termino))
                return Ok(empleados);

            termino = termino.Trim();

            var resultados = empleados.Where(e =>
                e.Identificacion.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                e.Nombre.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                e.PrimerApellido.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                e.SegundoApellido.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                e.SalarioMensual.ToString(
                    CultureInfo.InvariantCulture).Contains(termino) ||
                e.FechaIngreso.ToString("yyyy-MM-dd").Contains(termino) ||
                e.AreaTrabajo.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                e.Puesto.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                e.TipoJornada.Contains(
                    termino, StringComparison.OrdinalIgnoreCase));

            return Ok(resultados.ToList());
        }

        // POST: api/empleados
        // Registra un nuevo empleado.
        [HttpPost]
        public async Task<ActionResult<Empleado>> Crear(
            [FromBody] Empleado empleado)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var empleadoExistente =
                await _empleadoRep.ObtenerPorIdentificacionAsync(
                    empleado.Identificacion);

            if (empleadoExistente != null)
                return Conflict(
                    "Ya existe un empleado con esa identificación.");

            empleado.Id = Guid.NewGuid();

            await _empleadoRep.AgregarAsync(empleado);

            return CreatedAtAction(
                nameof(ObtenerId),
                new { id = empleado.Id },
                empleado);
        }

        // PUT: api/empleados/{id}
        // Actualiza los datos de un empleado.
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Actualizar(
            Guid id, [FromBody] Empleado empleado)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var empleadoExistente =
                await _empleadoRep.ObtenerPorIdAsync(id);

            if (empleadoExistente == null)
                return NotFound("No se encontró el empleado.");

            var identificacionExistente =
                await _empleadoRep.ObtenerPorIdentificacionAsync(
                    empleado.Identificacion);

            if (identificacionExistente != null &&
                identificacionExistente.Id != id)
            {
                return Conflict(
                    "Ya existe otro empleado con esa identificación.");
            }

            empleadoExistente.TipoIdentificacion = empleado.TipoIdentificacion;
            empleadoExistente.Identificacion = empleado.Identificacion;
            empleadoExistente.Nombre = empleado.Nombre;
            empleadoExistente.PrimerApellido = empleado.PrimerApellido;
            empleadoExistente.SegundoApellido = empleado.SegundoApellido;
            empleadoExistente.FechaNacimiento = empleado.FechaNacimiento;
            empleadoExistente.SalarioMensual = empleado.SalarioMensual;
            empleadoExistente.FechaIngreso = empleado.FechaIngreso;
            empleadoExistente.AreaTrabajo = empleado.AreaTrabajo;
            empleadoExistente.Puesto = empleado.Puesto;
            empleadoExistente.TipoJornada = empleado.TipoJornada;

            await _empleadoRep.ActualizarAsync(empleadoExistente);

            return NoContent();
        }

        // DELETE: api/empleados/{id}
        // Elimina un empleado que no tenga facturas asociadas.
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var empleado = await _empleadoRep.ObtenerPorIdAsync(id);

            if (empleado == null)
                return NotFound("No se encontró el empleado.");

            bool empleadoConFacturas =
                await _empleadoRep.TieneFacturasAsociadasAsync(id);

            if (empleadoConFacturas)
            {
                return Conflict(
                    "No se puede eliminar el empleado porque tiene facturas asociadas.");
            }

            await _empleadoRep.EliminarAsync(id);

            return NoContent();
        }
    }
}
