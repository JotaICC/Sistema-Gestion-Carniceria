
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using ModeloCarniceria;
using WebApplicationCarniceria.Services;

namespace WebApplicationCarniceria.Controllers
{
    // Controlador para gestionar los empleados.
    public class EmpleadosController : Controller
    {
        // Servicio encargado de comunicarse con la API de empleados.
        private readonly IServicioEmpleados _servicioEmpleados;

        // Se recibe el servicio mediante inyección de dependencias.
        public EmpleadosController(IServicioEmpleados servicioEmpleados)
        {
            _servicioEmpleados = servicioEmpleados;
        }

        // GET: muestra la lista de empleados.
        public async Task<IActionResult> Index()
        {
            var empleados = await _servicioEmpleados.ObtenerTodoAsync();

            return View(empleados);
        }

        // GET: busca empleados por identificación, nombre o apellidos.
        [HttpGet]
        public async Task<IActionResult> Buscar(string? termino)
        {
            var resultados = await _servicioEmpleados.BuscarAsync(termino);

            // Conserva el término para mostrarlo en la vista.
            ViewBag.Termino = termino;

            return View(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarLista()
        {
            var empleados = await _servicioEmpleados.ObtenerTodoAsync();
            return View("Lista", empleados);
        }

        // GET: consulta los datos de un empleado específico.
        [HttpGet]
        public async Task<IActionResult> Consultar(Guid id)
        {
            var empleado = await _servicioEmpleados.ObtenerIdAsync(id);

            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // GET: muestra el formulario para registrar un empleado.
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: valida y solicita el registro de un empleado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Empleado empleado)
        {
            // Comprueba que los datos recibidos sean válidos.
            if (!ModelState.IsValid)
            {
                return View(empleado);
            }

            // Obtiene los empleados actuales para comprobar duplicados.
            var empleados = await _servicioEmpleados.ObtenerTodoAsync();

            bool idExistente = empleados.Any(e =>
                e.Identificacion.Equals(
                    empleado.Identificacion,
                    StringComparison.OrdinalIgnoreCase));

            if (idExistente)
            {
                ModelState.AddModelError(
                    nameof(empleado.Identificacion),
                    "Esta identificación ya ha sido registrada previamente.");

                return View(empleado);
            }

            // Solicita al servicio que registre el nuevo empleado.
            await _servicioEmpleados.CrearAsync(empleado);

            TempData["Mensaje"] = "El empleado se registró correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: busca al empleado y muestra el formulario de actualización.
        [HttpGet]
        public async Task<IActionResult> Actualizar(Guid id)
        {
            var empleado = await _servicioEmpleados.ObtenerIdAsync(id);

            if (empleado == null)
            {
                return NotFound();
            }

            return View("Editar", empleado);
        }

        // POST: valida y solicita la actualización de un empleado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Empleado empleado)
        {
            // Comprueba que los datos recibidos sean válidos.
            if (!ModelState.IsValid)
            {
                return View("Editar", empleado);
            }

            // Comprueba que el empleado que se desea actualizar exista.
            var empleadoExistente =
                await _servicioEmpleados.ObtenerIdAsync(empleado.Id);

            if (empleadoExistente == null)
            {
                return NotFound();
            }

            // Obtiene los empleados para comprobar identificaciones duplicadas.
            var empleados = await _servicioEmpleados.ObtenerTodoAsync();

            bool idExistente = empleados.Any(e =>
                e.Id != empleado.Id &&
                e.Identificacion.Equals(
                    empleado.Identificacion,
                    StringComparison.OrdinalIgnoreCase));

            if (idExistente)
            {
                ModelState.AddModelError(
                    nameof(empleado.Identificacion),
                    "Esta identificación ya ha sido registrada previamente.");

                return View("Editar", empleado);
            }

            // Solicita al servicio que actualice los datos del empleado.
            bool empleadoActualizado =
                await _servicioEmpleados.ActualizarAsync(empleado);

            if (!empleadoActualizado)
            {
                return NotFound();
            }

            TempData["Mensaje"] = "El empleado se actualizó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: muestra los datos del empleado antes de eliminarlo.
        [HttpGet]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var empleado = await _servicioEmpleados.ObtenerIdAsync(id);

            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // POST: solicita la eliminación del empleado seleccionado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(Guid id)
        {
            bool eliminado = await _servicioEmpleados.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            TempData["Mensaje"] = "El empleado se eliminó correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
