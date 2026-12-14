
using AccesoDatosCarniceria.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ModeloCarniceria;

namespace WebApiCarniceria.Controllers
{
    // Controlador encargado de gestionar los productos.
    [ApiController]
    [Route("api/productos")]
    public class ApiProductosController : ControllerBase
    {
        private readonly IProductoRep _productoRep;
        private readonly IProveedorRep _proveedorRep;

        // Recibe los repositorios mediante inyección de dependencias.
        public ApiProductosController(
            IProductoRep productoRep,
            IProveedorRep proveedorRep)
        {
            _productoRep = productoRep;
            _proveedorRep = proveedorRep;
        }

        // GET: api/productos
        // Obtiene todos los productos registrados.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> ObtenerTodo()
        {
            var productos = await _productoRep.ObtenerTodosAsync();

            return Ok(productos);
        }

        // GET: api/productos/{id}
        // Consulta un producto por su identificador.
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Producto>> ObtenerId(Guid id)
        {
            var producto = await _productoRep.ObtenerPorIdAsync(id);

            if (producto == null)
                return NotFound("No se encontró el producto solicitado.");

            return Ok(producto);
        }

        // GET: api/productos/buscar?termino=...
        // Busca productos por código, nombre o categoría.
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Producto>>> Buscar(
            [FromQuery] string? termino)
        {
            var productos = await _productoRep.ObtenerTodosAsync();

            if (string.IsNullOrWhiteSpace(termino))
                return Ok(productos);

            termino = termino.Trim();

            var resultados = productos.Where(p =>
                p.CodigoProducto.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                p.NombreProducto.Contains(
                    termino, StringComparison.OrdinalIgnoreCase) ||
                p.CategoriaProducto.ToString().Contains(
                    termino, StringComparison.OrdinalIgnoreCase));

            return Ok(resultados.ToList());
        }

        // POST: api/productos
        // Registra un nuevo producto.
        [HttpPost]
        public async Task<ActionResult<Producto>> Crear(
            [FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            producto.CodigoProducto = producto.CodigoProducto.Trim();
            producto.NombreProducto = producto.NombreProducto.Trim();

            if (producto.ProveedorId == Guid.Empty)
                return BadRequest("Debe seleccionar un proveedor válido.");

            var proveedor = await _proveedorRep
                .ObtenerPorIdAsync(producto.ProveedorId);

            if (proveedor == null)
                return BadRequest("El proveedor seleccionado no existe.");

            var productoExistente = await _productoRep
                .ObtenerPorCodigoAsync(producto.CodigoProducto);

            if (productoExistente != null)
                return Conflict("Ya existe un producto con ese código.");

            producto.Id = Guid.NewGuid();

            await _productoRep.AgregarAsync(producto);

            return CreatedAtAction(
                nameof(ObtenerId),
                new { id = producto.Id },
                producto);
        }

        // PUT: api/productos/{id}
        // Actualiza un producto existente.
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Actualizar(
            Guid id, [FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != producto.Id)
                return BadRequest(
                    "El identificador de la ruta no coincide con el producto.");

            var productoExistente =
                await _productoRep.ObtenerPorIdAsync(id);

            if (productoExistente == null)
                return NotFound("No se encontró el producto.");

            producto.CodigoProducto = producto.CodigoProducto.Trim();
            producto.NombreProducto = producto.NombreProducto.Trim();

            if (producto.ProveedorId == Guid.Empty)
                return BadRequest("Debe seleccionar un proveedor válido.");

            var proveedor = await _proveedorRep
                .ObtenerPorIdAsync(producto.ProveedorId);

            if (proveedor == null)
                return BadRequest("El proveedor seleccionado no existe.");

            var codigoExistente = await _productoRep
                .ObtenerPorCodigoAsync(producto.CodigoProducto);

            if (codigoExistente != null && codigoExistente.Id != id)
                return Conflict("Ya existe otro producto con ese código.");

            productoExistente.CodigoProducto = producto.CodigoProducto;
            productoExistente.NombreProducto = producto.NombreProducto;
            productoExistente.CategoriaProducto = producto.CategoriaProducto;
            productoExistente.UnidadMedida = producto.UnidadMedida;
            productoExistente.PrecioUnidad = producto.PrecioUnidad;
            productoExistente.ExistenciaActual = producto.ExistenciaActual;
            productoExistente.ExistenciaMinima = producto.ExistenciaMinima;
            productoExistente.ProveedorId = producto.ProveedorId;

            await _productoRep.ActualizarAsync(productoExistente);

            return NoContent();
        }

        // DELETE: api/productos/{id}
        // Elimina un producto que no tenga detalles de facturas asociados.
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var producto = await _productoRep.ObtenerPorIdAsync(id);

            if (producto == null)
                return NotFound("No se encontró el producto.");

            bool productoEnFactura =
                await _productoRep.TieneFacturasAsociadasAsync(id);

            if (productoEnFactura)
            {
                return Conflict(
                    "No se puede eliminar el producto porque está asociado a una o varias facturas.");
            }

            await _productoRep.EliminarAsync(id);

            return NoContent();
        }
    }
}
