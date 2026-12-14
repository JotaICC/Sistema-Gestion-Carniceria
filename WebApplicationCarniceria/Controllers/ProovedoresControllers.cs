
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ModeloCarniceria;
using WebApplicationCarniceria.Services;

namespace WebApplicationCarniceria.Controllers
{
    // Controlador para gestionar los proveedores.
    public class ProveedoresController : Controller
    {
        private readonly IServicioProveedores _servicioProveedores;

        public ProveedoresController(IServicioProveedores servicioProveedores)
        {
            _servicioProveedores = servicioProveedores;
        }

        // GET: muestra el menú principal de proveedores.
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // GET: muestra todos los proveedores registrados.
        [HttpGet]
        public async Task<IActionResult> ConsultarLista()
        {
            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            return View("Lista", proveedores);
        }

        // GET: busca proveedores por identificación, razón social o contacto.
        [HttpGet]
        public async Task<IActionResult> Buscar(string? termino)
        {
            var resultados = await _servicioProveedores.BuscarAsync(termino);

            ViewBag.Termino = termino;

            return View(resultados);
        }

        // GET: consulta un proveedor específico.
        [HttpGet]
        public async Task<IActionResult> Consultar(Guid id)
        {
            var proveedor = await _servicioProveedores.ObtenerIdAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // GET: muestra el formulario de registro.
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: registra un proveedor.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Proveedor proveedor)
        {
            if (!ModelState.IsValid)
            {
                return View(proveedor);
            }

            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            bool idExistente = proveedores.Any(p =>
                p.Identificacion.Equals(
                    proveedor.Identificacion,
                    StringComparison.OrdinalIgnoreCase));

            if (idExistente)
            {
                ModelState.AddModelError(
                    nameof(proveedor.Identificacion),
                    "Esta identificación ya ha sido registrada previamente.");

                return View(proveedor);
            }

            await _servicioProveedores.CrearAsync(proveedor);

            TempData["Mensaje"] = "El proveedor se registró correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: muestra el formulario de actualización.
        [HttpGet]
        public async Task<IActionResult> Actualizar(Guid id)
        {
            var proveedor = await _servicioProveedores.ObtenerIdAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // POST: actualiza un proveedor.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Proveedor proveedor)
        {
            if (!ModelState.IsValid)
            {
                return View(proveedor);
            }

            var proveedorExistente =
                await _servicioProveedores.ObtenerIdAsync(proveedor.Id);

            if (proveedorExistente == null)
            {
                return NotFound();
            }

            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            bool idExistente = proveedores.Any(p =>
                p.Id != proveedor.Id &&
                p.Identificacion.Equals(
                    proveedor.Identificacion,
                    StringComparison.OrdinalIgnoreCase));

            if (idExistente)
            {
                ModelState.AddModelError(
                    nameof(proveedor.Identificacion),
                    "Esta identificación ya ha sido registrada previamente.");

                return View(proveedor);
            }

            bool proveedorActualizado =
                await _servicioProveedores.ActualizarAsync(proveedor);

            if (!proveedorActualizado)
            {
                return NotFound();
            }

            TempData["Mensaje"] = "El proveedor se actualizó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: muestra los datos antes de eliminar.
        [HttpGet]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var proveedor = await _servicioProveedores.ObtenerIdAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // POST: confirma la eliminación.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(Guid id)
        {
            bool eliminado = await _servicioProveedores.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            TempData["Mensaje"] = "El proveedor se eliminó correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
