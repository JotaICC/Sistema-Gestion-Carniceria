
using AccesoDatosCarniceria.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ModeloCarniceria;

namespace WebApiCarniceria.Controllers
{
    // Controlador encargado de gestionar las facturas.
    [ApiController]
    [Route("api/facturas")]
    public class ApiFacturasController : ControllerBase
    {
        private readonly IFacturaRep _facturaRep;
        private readonly IClienteRep _clienteRep;
        private readonly IEmpleadoRep _empleadoRep;

        // Recibe los repositorios mediante inyección de dependencias.
        public ApiFacturasController(
            IFacturaRep facturaRep,
            IClienteRep clienteRep,
            IEmpleadoRep empleadoRep)
        {
            _facturaRep = facturaRep;
            _clienteRep = clienteRep;
            _empleadoRep = empleadoRep;
        }

        // GET: api/facturas
        // Obtiene todas las facturas registradas.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Factura>>> ObtenerTodo()
        {
            var facturas = await _facturaRep.ObtenerTodasAsync();

            return Ok(facturas);
        }

        // GET: api/facturas/{id}
        // Consulta una factura por su identificador.
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Factura>> ObtenerId(Guid id)
        {
            var factura = await _facturaRep.ObtenerPorIdAsync(id);

            if (factura == null)
                return NotFound("No se encontró la factura solicitada.");

            return Ok(factura);
        }

        // GET: api/facturas/numero/{numero}
        // Consulta una factura por su número.
        [HttpGet("numero/{numero}")]
        public async Task<ActionResult<Factura>> ObtenerNumero(string numero)
        {
            var factura = await _facturaRep.ObtenerPorNumeroAsync(numero);

            if (factura == null)
                return NotFound(
                    "No se encontró una factura con ese número.");

            return Ok(factura);
        }

        // GET: api/facturas/cliente/{clienteId}
        // Consulta las facturas asociadas a un cliente.
        [HttpGet("cliente/{clienteId:guid}")]
        public async Task<ActionResult<IEnumerable<Factura>>> ObtenerPorCliente(
            Guid clienteId)
        {
            var facturas = await _facturaRep.ObtenerTodasAsync();

            var resultados = facturas
                .Where(f => f.ClienteId == clienteId)
                .ToList();

            return Ok(resultados);
        }

        // POST: api/facturas
        // Registra una factura pendiente.
        [HttpPost]
        public async Task<ActionResult<Factura>> Crear(
            [FromBody] Factura factura)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (factura.ClienteId == Guid.Empty)
                return BadRequest("Debe seleccionar un cliente.");

            if (factura.EmpleadoId == Guid.Empty)
                return BadRequest("Debe seleccionar un empleado.");

            if (factura.Detalles == null || !factura.Detalles.Any())
                return BadRequest(
                    "La factura debe contener al menos un producto.");

            if (factura.PorcentajeDescuento < 0 ||
                factura.PorcentajeDescuento > 25)
                return BadRequest(
                    "El descuento debe estar entre 0 % y 25 %.");

            if (factura.Detalles.Any(d => d.Cantidad <= 0))
                return BadRequest(
                    "La cantidad de cada producto debe ser mayor que cero.");

            if (factura.Detalles
                .GroupBy(d => d.ProductoId).Any(g => g.Count() > 1))
                return BadRequest(
                    "No se permite repetir un producto en los detalles de la factura.");

            factura.NumeroFactura = GenerarNumeroFactura();
            factura.Estado = EstadoFactura.Pendiente;

            try
            {
                await _facturaRep.AgregarAsync(factura);

                return CreatedAtAction(
                    nameof(ObtenerId),
                    new { id = factura.Id },
                    factura);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/facturas/{id}/pagar
        // Marca una factura como pagada y descuenta las existencias.
        [HttpPut("{id:guid}/pagar")]
        public async Task<IActionResult> Pagar(Guid id)
        {
            try
            {
                await _facturaRep.PagarAsync(id);

                var factura = await _facturaRep.ObtenerPorIdAsync(id);

                return Ok(factura);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/facturas/{id}
        // Actualiza una factura existente.
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Actualizar(
            Guid id, [FromBody] Factura facturaActualizada)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != facturaActualizada.Id)
                return BadRequest(
                    "El identificador de la ruta no coincide con la factura.");

            if (facturaActualizada.ClienteId == Guid.Empty ||
                facturaActualizada.EmpleadoId == Guid.Empty)
                return BadRequest(
                    "Debe seleccionar un cliente y un empleado.");

            if (facturaActualizada.PorcentajeDescuento < 0 ||
                facturaActualizada.PorcentajeDescuento > 25)
                return BadRequest(
                    "El descuento debe estar entre 0 % y 25 %.");

            if (facturaActualizada.Detalles == null ||
                !facturaActualizada.Detalles.Any())
                return BadRequest(
                    "La factura debe contener al menos un producto.");

            if (facturaActualizada.Detalles.Any(d => d.Cantidad <= 0))
                return BadRequest(
                    "Todas las cantidades deben ser mayores que cero.");

            if (facturaActualizada.Detalles
                .GroupBy(d => d.ProductoId).Any(g => g.Count() > 1))
                return BadRequest(
                    "No se permite repetir un producto en los detalles de la factura.");

            try
            {
                await _facturaRep.ActualizarAsync(facturaActualizada);

                var factura = await _facturaRep.ObtenerPorIdAsync(id);

                return Ok(factura);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/facturas/{id}/anular
        // Anula una factura pagada y devuelve las existencias.
        [HttpPut("{id:guid}/anular")]
        public async Task<IActionResult> Anular(Guid id)
        {
            try
            {
                await _facturaRep.AnularAsync(id);

                var factura = await _facturaRep.ObtenerPorIdAsync(id);

                return Ok(factura);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/facturas/{id}
        // Elimina únicamente facturas pendientes.
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            try
            {
                await _facturaRep.EliminarAsync(id);

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/facturas/reporte-semanal?fecha=2026-11-25
        // Obtiene las ventas pagadas de lunes a domingo.
        [HttpGet("reporte-semanal")]
        public async Task<IActionResult> ObtenerReporteSemanal(
            [FromQuery] DateTime? fecha)
        {
            DateTime fechaConsulta = fecha ?? DateTime.Today;

            var facturas = await _facturaRep
                .ObtenerReporteSemanalAsync(fechaConsulta);

            var clientes = await _clienteRep.ObtenerTodosAsync();
            var empleados = await _empleadoRep.ObtenerTodosAsync();

            var reporte = facturas.Select(f =>
            {
                var cliente = clientes.FirstOrDefault(
                    c => c.Id == f.ClienteId);

                var empleado = empleados.FirstOrDefault(
                    e => e.Id == f.EmpleadoId);

                return new
                {
                    f.NumeroFactura,
                    f.FechaHora,
                    Cliente = cliente == null
                        ? "No disponible"
                        : $"{cliente.Nombre} {cliente.PrimerApellido} {cliente.SegundoApellido}",
                    Empleado = empleado == null
                        ? "No disponible"
                        : $"{empleado.Nombre} {empleado.PrimerApellido} {empleado.SegundoApellido}",
                    f.Subtotal,
                    f.PorcentajeDescuento,
                    f.MontoDescuento,
                    f.BaseGravable,
                    f.IVA,
                    f.Total
                };
            }).ToList();

            decimal totalSemanal = facturas.Sum(f => f.Total);

            return Ok(new
            {
                FechaConsulta = fechaConsulta.Date,
                TotalFacturas = facturas.Count,
                TotalSemanal = totalSemanal,
                Facturas = reporte
            });
        }

        // Genera un número único para cada factura.
        private static string GenerarNumeroFactura()
        {
            return "FAC-" +
                DateTime.Now.ToString("yyyyMMddHHmmss") +
                "-" +
                Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        }
    }
}
