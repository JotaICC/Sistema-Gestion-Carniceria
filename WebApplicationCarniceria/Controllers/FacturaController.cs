
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplicationCarniceria.Services;
using WebApplicationCarniceria.Models;

namespace WebApplicationCarniceria.Controllers
{
    public class FacturasController : Controller
    {
        private readonly IServicioFacturas _servicioFacturas;
        private readonly IServicioClientes _servicioClientes;
        private readonly IServicioEmpleados _servicioEmpleados;
        private readonly IServicioProductos _servicioProductos;

        public FacturasController(
            IServicioFacturas servicioFacturas,
            IServicioClientes servicioClientes,
            IServicioEmpleados servicioEmpleados,
            IServicioProductos servicioProductos)
        {
            _servicioFacturas = servicioFacturas;
            _servicioClientes = servicioClientes;
            _servicioEmpleados = servicioEmpleados;
            _servicioProductos = servicioProductos;
        }

        // GET: Facturas/Index
        // Muestra la página principal del módulo de facturación.
        public IActionResult Index()
        {
            return View();
        }

        // GET: Facturas/Consultar
        // Consulta todas las facturas registradas.
        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            var facturas = await _servicioFacturas.ObtenerTodasAsync();

            return View(facturas);
        }

        // GET: Facturas/Buscar
        // Muestra el formulario de búsqueda.
        [HttpGet]
        public IActionResult Buscar()
        {
            ViewBag.Termino = "";
            return View(new List<Factura>());
        }

        // POST: Facturas/Buscar
        // Busca facturas por número de factura o por identificador del cliente.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buscar(string termino)
        {
            ViewBag.Termino = termino;

            if (string.IsNullOrWhiteSpace(termino))
            {
                ViewBag.Mensaje =
                    "Ingrese el número de factura o el identificador del cliente.";

                return View(new List<Factura>());
            }

            termino = termino.Trim();

            var resultados = new List<Factura>();

            // Primero se determina si el criterio corresponde al identificador
            // de un cliente.
            if (Guid.TryParse(termino, out Guid clienteId))
            {
                resultados = await _servicioFacturas.ObtenerPorClienteAsync(clienteId);
            }
            else
            {
                // Si no es un GUID, se busca por número de factura.
                var factura = await _servicioFacturas.BuscarPorNumeroAsync(termino);

                if (factura != null)
                {
                    resultados.Add(factura);
                }
            }

            if (resultados.Count == 0)
            {
                ViewBag.Mensaje =
                    "No se encontraron facturas con ese criterio.";
            }

            return View(resultados);
        }

        // GET: Facturas/ConsultarDetalle/{id}
        // Consulta la información completa de una factura.
        [HttpGet]
        public async Task<IActionResult> ConsultarDetalle(Guid id)
        {
            var factura = await _servicioFacturas.ObtenerPorIdAsync(id);

            if (factura == null)
            {
                return NotFound();
            }

            return View(factura);
        }

        // GET: Facturas/Crear
        // Muestra el formulario para registrar una factura.
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarDatosFormularioAsync();

            return View(new Factura
            {
                FechaHora = DateTime.Now,
                Estado = EstadoFactura.Pendiente,
                Detalles = new List<DetalleFactura>()
            });
        }

        // POST: Facturas/Crear
        // Valida y registra una factura mediante la API.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Factura factura)
        {
            if (factura.ClienteId == Guid.Empty)
            {
                ModelState.AddModelError(
                    nameof(factura.ClienteId),
                    "Debe seleccionar un cliente.");
            }

            if (factura.EmpleadoId == Guid.Empty)
            {
                ModelState.AddModelError(
                    nameof(factura.EmpleadoId),
                    "Debe seleccionar un empleado.");
            }

            if (factura.Detalles == null || factura.Detalles.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(factura.Detalles),
                    "Debe agregar al menos un producto a la factura.");
            }

            if (!ModelState.IsValid)
            {
                await CargarDatosFormularioAsync(
                    factura.ClienteId,
                    factura.EmpleadoId);

                return View(factura);
            }

            var resultado = await _servicioFacturas.CrearAsync(factura);

            if (resultado == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible registrar la factura. Verifique los datos y las existencias.");

                await CargarDatosFormularioAsync(
                    factura.ClienteId,
                    factura.EmpleadoId);

                return View(factura);
            }

            TempData["Mensaje"] =
                "La factura se registró correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Facturas/Actualizar/{id}
        // Muestra los datos de una factura para su actualización.
        [HttpGet]
        public async Task<IActionResult> Actualizar(Guid id)
        {
            var factura = await _servicioFacturas.ObtenerPorIdAsync(id);

            if (factura == null)
            {
                return NotFound();
            }

            if (factura.Estado == EstadoFactura.Anulada)
            {
                TempData["Mensaje"] =
                    "No se pueden modificar facturas anuladas.";

                return RedirectToAction(nameof(Consultar));
            }

            await CargarDatosFormularioAsync(
                factura.ClienteId,
                factura.EmpleadoId);

            return View(factura);
        }

        // POST: Facturas/Actualizar
        // Valida y actualiza una factura mediante la API.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Factura factura)
        {
            if (factura.Detalles == null || factura.Detalles.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(factura.Detalles),
                    "La factura debe contener al menos un producto.");
            }

            if (!ModelState.IsValid)
            {
                await CargarDatosFormularioAsync(
                    factura.ClienteId,
                    factura.EmpleadoId);

                return View(factura);
            }

            var resultado = await _servicioFacturas.ActualizarAsync(
                factura.Id,
                factura);

            if (resultado == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible actualizar la factura. Verifique su estado, los productos y las existencias.");

                await CargarDatosFormularioAsync(
                    factura.ClienteId,
                    factura.EmpleadoId);

                return View(factura);
            }

            TempData["Mensaje"] =
                "La factura se actualizó correctamente.";

            return RedirectToAction(nameof(Consultar));
        }

        // POST: Facturas/Pagar
        // Confirma el pago de una factura.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pagar(Guid id)
        {
            var factura = await _servicioFacturas.ObtenerPorIdAsync(id);

            if (factura == null)
            {
                return NotFound();
            }

            if (factura.Estado != EstadoFactura.Pendiente)
            {
                TempData["Mensaje"] =
                    "Solamente se pueden pagar facturas pendientes.";

                return RedirectToAction(nameof(Consultar));
            }

            var resultado = await _servicioFacturas.PagarAsync(id);

            TempData["Mensaje"] = resultado != null
                ? "La factura se pagó correctamente y se actualizó el inventario."
                : "No fue posible realizar el pago de la factura.";

            return RedirectToAction(nameof(Consultar));
        }

        // POST: Facturas/Anular
        // Confirma la anulación de una factura.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(Guid id)
        {
            var factura = await _servicioFacturas.ObtenerPorIdAsync(id);

            if (factura == null)
            {
                return NotFound();
            }

            if (factura.Estado != EstadoFactura.Pagada)
            {
                TempData["Mensaje"] =
                    "Solamente se pueden anular facturas pagadas.";

                return RedirectToAction(nameof(Consultar));
            }

            var resultado = await _servicioFacturas.AnularAsync(id);

            TempData["Mensaje"] = resultado != null
                ? "La factura se anuló correctamente y se restituyó el inventario."
                : "No fue posible anular la factura.";

            return RedirectToAction(nameof(Consultar));
        }

        // GET: Facturas/Eliminar/{id}
        // Muestra los datos de la factura antes de eliminarla.
        [HttpGet]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var factura = await _servicioFacturas.ObtenerPorIdAsync(id);

            if (factura == null)
            {
                return NotFound();
            }

            if (factura.Estado != EstadoFactura.Pendiente)
            {
                TempData["Mensaje"] =
                    "Solamente se pueden eliminar facturas pendientes.";

                return RedirectToAction(nameof(Consultar));
            }

            return View(factura);
        }

        // POST: Facturas/Eliminar
        // Elimina una factura pendiente después de confirmar la operación.
        [HttpPost]
        [ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(Guid id)
        {
            bool eliminado = await _servicioFacturas.EliminarAsync(id);

            if (!eliminado)
            {
                TempData["Mensaje"] =
                    "No fue posible eliminar la factura. Compruebe que esté pendiente.";

                return RedirectToAction(nameof(Consultar));
            }

            TempData["Mensaje"] =
                "La factura se eliminó correctamente.";

            return RedirectToAction(nameof(Consultar));
        }

        [HttpGet]
        public async Task<IActionResult> ReporteSemanal(DateTime? fecha)
        {
            DateTime fechaConsulta = fecha ?? DateTime.Today;

            var reporte = await _servicioFacturas.ObtenerReporteSemanalAsync(
                fechaConsulta);

            ViewBag.FechaSeleccionada = fechaConsulta.ToString("yyyy-MM-dd");

            if (reporte == null)
            {
                ViewBag.Mensaje = "No fue posible obtener el reporte de ventas.";

                return View("~/Views/Facturas/ReporteSemanal.cshtml",
                    new ReporteVentasSemanal());
            }

            return View("~/Views/Facturas/ReporteSemanal.cshtml", reporte);
        }

        // Carga los clientes, empleados y productos disponibles
        // para utilizarlos en los formularios de facturación.
        private async Task CargarDatosFormularioAsync(
            Guid? clienteSeleccionado = null,
            Guid? empleadoSeleccionado = null)
        {
            var clientes = await _servicioClientes.ObtenerTodoAsync();

            var empleados = await _servicioEmpleados.ObtenerTodoAsync();

            var productos = await _servicioProductos.ObtenerTodoAsync();

            ViewBag.Clientes = new SelectList(
                clientes,
                "Id",
                "Identificacion",
                clienteSeleccionado);

            ViewBag.Empleados = new SelectList(
                empleados,
                "Id",
                "Identificacion",
                empleadoSeleccionado);

            ViewBag.Productos = productos;
        }
    }
}
