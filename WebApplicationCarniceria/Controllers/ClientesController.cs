
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using ModeloCarniceria;
using WebApplicationCarniceria.Services;

namespace WebApplicationCarniceria.Controllers
{
    public class ClientesController : Controller
    {
        // Servicio encargado de comunicarse con la API de clientes.
        private readonly IServicioClientes _servicioClientes;

        // Se recibe el servicio mediante inyección de dependencias.
        public ClientesController(IServicioClientes servicioClientes)
        {
            _servicioClientes = servicioClientes;
        }

        // GET: muestra la lista de clientes.
        public async Task<IActionResult> Index()
        {
            var clientes = await _servicioClientes.ObtenerTodoAsync();

            return View(clientes);
        }

        // GET: busca clientes por identificación, nombre o apellidos.
        [HttpGet]
        public async Task<IActionResult> Buscar(string? termino)
        {
            var resultados = await _servicioClientes.BuscarAsync(termino);

            // Conserva el término para mostrarlo en la vista.
            ViewBag.Termino = termino;

            return View(resultados);
        }

        // GET: consulta los datos de un cliente específico.
        [HttpGet]
        public async Task<IActionResult> Consultar(Guid id)
        {
            var cliente = await _servicioClientes.ObtenerIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: muestra el formulario para registrar un cliente.
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: valida y solicita el registro de un cliente.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Cliente cliente)
        {
            // Comprueba que los datos recibidos sean válidos.
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            // Obtiene los clientes actuales para comprobar duplicados.
            var clientes = await _servicioClientes.ObtenerTodoAsync();

            bool idExistente = clientes.Any(c =>
                c.Identificacion.Equals(
                    cliente.Identificacion,
                    StringComparison.OrdinalIgnoreCase));

            if (idExistente)
            {
                ModelState.AddModelError(
                    nameof(cliente.Identificacion),
                    "Esta identificación ya ha sido registrada previamente.");

                return View(cliente);
            }

            // Solicita al servicio que registre el nuevo cliente.
            await _servicioClientes.CrearAsync(cliente);

            return RedirectToAction(nameof(Index));
        }

        // GET: busca al cliente y muestra el formulario de actualización.
        [HttpGet]
        public async Task<IActionResult> Actualizar(Guid id)
        {
            var cliente = await _servicioClientes.ObtenerIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: valida y solicita la actualización de un cliente.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Cliente cliente)
        {
            // Comprueba que los datos recibidos sean válidos.
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            // Comprueba que el cliente que se desea actualizar exista.
            var clienteExistente =
                await _servicioClientes.ObtenerIdAsync(cliente.Id);

            if (clienteExistente == null)
            {
                return NotFound();
            }

            // Obtiene los clientes para comprobar identificaciones duplicadas.
            var clientes = await _servicioClientes.ObtenerTodoAsync();

            bool idExistente = clientes.Any(c =>
                c.Id != cliente.Id &&
                c.Identificacion.Equals(
                    cliente.Identificacion,
                    StringComparison.OrdinalIgnoreCase));

            if (idExistente)
            {
                ModelState.AddModelError(
                    nameof(cliente.Identificacion),
                    "Esta identificación ya ha sido registrada previamente.");

                return View(cliente);
            }

            // Solicita al servicio que actualice los datos del cliente.
            bool clienteActualizado =
                await _servicioClientes.ActualizarAsync(cliente);

            if (!clienteActualizado)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: muestra los datos del cliente antes de eliminarlo.
        [HttpGet]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            var cliente = await _servicioClientes.ObtenerIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: solicita la eliminación del cliente seleccionado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(Guid id)
        {
            bool eliminado = await _servicioClientes.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
