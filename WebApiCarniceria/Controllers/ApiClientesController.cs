
using AccesoDatosCarniceria.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ModeloCarniceria;

namespace WebApiCarniceria.Controllers
{
    // Controlador encargado de gestionar los clientes mediante la API.
    [ApiController]
    [Route("api/clientes")]
    public class ApiClientesController : ControllerBase
    {
        private readonly IClienteRep _clienteRep;

        // Recibe el repositorio de clientes mediante inyección de dependencias.
        public ApiClientesController(IClienteRep clienteRep)
        {
            _clienteRep = clienteRep;
        }

        // GET: api/clientes
        // Consulta todos los clientes registrados.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> ObtenerTodo()
        {
            var clientes = await _clienteRep.ObtenerTodosAsync();

            return Ok(clientes);
        }

        // GET: api/clientes/{id}
        // Consulta un cliente por su identificador.
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Cliente>> ObtenerId(Guid id)
        {
            var cliente = await _clienteRep.ObtenerPorIdAsync(id);

            if (cliente == null)
                return NotFound("No se encontró el cliente.");

            return Ok(cliente);
        }

        // GET: api/clientes/buscar?termino=carlos
        // Busca clientes por identificación, nombre o apellidos.
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Cliente>>> Buscar(
            [FromQuery] string? termino)
        {
            var clientes = await _clienteRep.ObtenerTodosAsync();

            if (string.IsNullOrWhiteSpace(termino))
                return Ok(clientes);

            termino = termino.Trim();

            var resultados = clientes.Where(c =>
                c.Identificacion.Contains(termino,
                    StringComparison.OrdinalIgnoreCase) ||
                c.Nombre.Contains(termino,
                    StringComparison.OrdinalIgnoreCase) ||
                c.PrimerApellido.Contains(termino,
                    StringComparison.OrdinalIgnoreCase) ||
                c.SegundoApellido.Contains(termino,
                    StringComparison.OrdinalIgnoreCase));

            return Ok(resultados.ToList());
        }

        // POST: api/clientes
        // Registra un nuevo cliente.
        [HttpPost]
        public async Task<ActionResult<Cliente>> Crear(
            [FromBody] Cliente cliente)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var clienteExistente =
                await _clienteRep.ObtenerPorIdentificacionAsync(
                    cliente.Identificacion);

            if (clienteExistente != null)
                return Conflict(
                    "Ya existe un cliente con esa identificación.");

            cliente.Id = Guid.NewGuid();

            await _clienteRep.AgregarAsync(cliente);

            return CreatedAtAction(
                nameof(ObtenerId),
                new { id = cliente.Id },
                cliente);
        }

        // PUT: api/clientes/{id}
        // Actualiza los datos de un cliente existente.
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Actualizar(
            Guid id, [FromBody] Cliente cliente)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var clienteExistente =
                await _clienteRep.ObtenerPorIdAsync(id);

            if (clienteExistente == null)
                return NotFound("No se encontró el cliente.");

            var identificacionExistente =
                await _clienteRep.ObtenerPorIdentificacionAsync(
                    cliente.Identificacion);

            if (identificacionExistente != null &&
                identificacionExistente.Id != id)
            {
                return Conflict(
                    "Ya existe otro cliente con esa identificación.");
            }

            clienteExistente.TipoIdentificacion = cliente.TipoIdentificacion;
            clienteExistente.Identificacion = cliente.Identificacion;
            clienteExistente.Nombre = cliente.Nombre;
            clienteExistente.PrimerApellido = cliente.PrimerApellido;
            clienteExistente.SegundoApellido = cliente.SegundoApellido;
            clienteExistente.FechaNacimiento = cliente.FechaNacimiento;

            await _clienteRep.ActualizarAsync(clienteExistente);

            return NoContent();
        }

        // DELETE: api/clientes/{id}
        // Elimina un cliente que no tenga facturas asociadas.
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var cliente = await _clienteRep.ObtenerPorIdAsync(id);

            if (cliente == null)
                return NotFound("No se encontró el cliente.");

            bool clienteConFacturas = await _clienteRep
                .TieneFacturasAsociadasAsync(id);

            if (clienteConFacturas)
            {
                return Conflict(
                    "No se puede eliminar el cliente porque tiene facturas asociadas.");
            }

            await _clienteRep.EliminarAsync(id);

            return NoContent();
        }
    }
}
