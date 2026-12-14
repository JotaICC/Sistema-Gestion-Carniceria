
using AccesoDatosCarniceria.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ModeloCarniceria;

namespace WebApiCarniceria.Controllers
{
    // Controlador encargado de gestionar los proveedores.
    [ApiController]
    [Route("api/proveedores")]
    public class ApiProveedoresController : ControllerBase
    {
        private readonly IProveedorRep _proveedorRep;

        // Recibe el repositorio mediante inyección de dependencias.
        public ApiProveedoresController(IProveedorRep proveedorRep)
        {
            _proveedorRep = proveedorRep;
        }

        // GET: api/proveedores
        // Obtiene todos los proveedores registrados.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> ObtenerTodo()
        {
            var proveedores = await _proveedorRep.ObtenerTodosAsync();

            return Ok(proveedores);
        }

        // GET: api/proveedores/{id}
        // Consulta un proveedor por su identificador.
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Proveedor>> ObtenerId(Guid id)
        {
            var proveedor = await _proveedorRep.ObtenerPorIdAsync(id);

            if (proveedor == null)
                return NotFound("No se encontró el proveedor solicitado.");

            return Ok(proveedor);
        }

        // GET: api/proveedores/buscar?termino=...
        // Busca proveedores por identificación, razón social o contacto.
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Proveedor>>> Buscar(
            [FromQuery] string? termino)
        {
            var proveedores = await _proveedorRep.ObtenerTodosAsync();

            if (string.IsNullOrWhiteSpace(termino))
                return Ok(proveedores);

            termino = termino.Trim();

            var resultados = proveedores.Where(p =>
                p.Identificacion.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                p.RazonSocial.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                p.NombrePersonaContacto.Contains(
                    termino, StringComparison.OrdinalIgnoreCase));

            return Ok(resultados.ToList());
        }

        // POST: api/proveedores
        // Registra un nuevo proveedor.
        [HttpPost]
        public async Task<ActionResult<Proveedor>> Crear(
            [FromBody] Proveedor proveedor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            proveedor.Identificacion = proveedor.Identificacion.Trim();
            proveedor.RazonSocial = proveedor.RazonSocial.Trim();
            proveedor.NombrePersonaContacto =
                proveedor.NombrePersonaContacto.Trim();
            proveedor.Telefono = proveedor.Telefono.Trim();
            proveedor.Email = proveedor.Email.Trim();

            var proveedorExistente = await _proveedorRep
                .ObtenerPorIdentificacionAsync(proveedor.Identificacion);

            if (proveedorExistente != null)
                return Conflict(
                    "Ya existe un proveedor con esa identificación.");

            proveedor.Id = Guid.NewGuid();

            await _proveedorRep.AgregarAsync(proveedor);

            return CreatedAtAction(
                nameof(ObtenerId),
                new { id = proveedor.Id },
                proveedor);
        }

        // PUT: api/proveedores/{id}
        // Actualiza un proveedor existente.
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Actualizar(
            Guid id, [FromBody] Proveedor proveedor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var proveedorExistente =
                await _proveedorRep.ObtenerPorIdAsync(id);

            if (proveedorExistente == null)
                return NotFound("No se encontró el proveedor.");

            proveedor.Identificacion = proveedor.Identificacion.Trim();
            proveedor.RazonSocial = proveedor.RazonSocial.Trim();
            proveedor.NombrePersonaContacto =
                proveedor.NombrePersonaContacto.Trim();
            proveedor.Telefono = proveedor.Telefono.Trim();
            proveedor.Email = proveedor.Email.Trim();

            var identificacionExistente = await _proveedorRep
                .ObtenerPorIdentificacionAsync(proveedor.Identificacion);

            if (identificacionExistente != null &&
                identificacionExistente.Id != id)
            {
                return Conflict(
                    "Ya existe otro proveedor con esa identificación.");
            }

            proveedorExistente.TipoIdentificacion =
                proveedor.TipoIdentificacion;
            proveedorExistente.Identificacion =
                proveedor.Identificacion;
            proveedorExistente.RazonSocial =
                proveedor.RazonSocial;
            proveedorExistente.NombrePersonaContacto =
                proveedor.NombrePersonaContacto;
            proveedorExistente.Telefono =
                proveedor.Telefono;
            proveedorExistente.Email =
                proveedor.Email;
            proveedorExistente.TipoSuministro =
                proveedor.TipoSuministro;
            proveedorExistente.FrecuenciaEntrega =
                proveedor.FrecuenciaEntrega;

            await _proveedorRep.ActualizarAsync(proveedorExistente);

            return NoContent();
        }

        // DELETE: api/proveedores/{id}
        // Elimina un proveedor que no tenga productos asociados.
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var proveedor = await _proveedorRep.ObtenerPorIdAsync(id);

            if (proveedor == null)
                return NotFound("No se encontró el proveedor.");

            bool tieneProductos =
                await _proveedorRep.TieneProductosAsociadosAsync(id);

            if (tieneProductos)
            {
                return Conflict(
                    "No se puede eliminar el proveedor porque tiene productos asociados.");
            }

            await _proveedorRep.EliminarAsync(id);

            return NoContent();
        }
    }
}
