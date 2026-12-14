
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ModeloCarniceria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplicationCarniceria.Services;

namespace WebApplicationCarniceria.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IServicioProductos _servicioProductos;
        private readonly IServicioProveedores _servicioProveedores;

        public ProductosController(
            IServicioProductos servicioProductos,
            IServicioProveedores servicioProveedores)
        {
            _servicioProductos = servicioProductos;
            _servicioProveedores = servicioProveedores;
        }

        // GET: Productos/Index
        // Muestra la página principal del módulo de productos.
        public IActionResult Index()
        {
            return View();
        }

        // GET: Productos/Crear
        // Muestra el formulario para registrar un producto.
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarProveedoresAsync();

            return View();
        }

        // POST: Productos/Crear
        // Valida los datos y registra el producto mediante la API.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto)
        {
            if (producto.ProveedorId == Guid.Empty)
            {
                ModelState.AddModelError(
                    nameof(producto.ProveedorId),
                    "Debe seleccionar un proveedor.");
            }

            if (!ModelState.IsValid)
            {
                await CargarProveedoresAsync(producto.ProveedorId);
                return View(producto);
            }

            // Consultar los proveedores para verificar la selección.
            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            bool proveedorExiste = proveedores.Any(p =>
                p.Id == producto.ProveedorId);

            if (!proveedorExiste)
            {
                ModelState.AddModelError(
                    nameof(producto.ProveedorId),
                    "El proveedor seleccionado no existe.");

                await CargarProveedoresAsync(producto.ProveedorId);
                return View(producto);
            }

            // Comprobar que el código no esté registrado.
            var productos = await _servicioProductos.ObtenerTodoAsync();

            bool codigoExiste = productos.Any(p =>
                p.CodigoProducto.Equals(
                    producto.CodigoProducto.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (codigoExiste)
            {
                ModelState.AddModelError(
                    nameof(producto.CodigoProducto),
                    "Ya existe un producto registrado con ese código.");

                await CargarProveedoresAsync(producto.ProveedorId);
                return View(producto);
            }

            await _servicioProductos.CrearAsync(producto);

            TempData["Mensaje"] =
                "El producto se registró correctamente.";

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            // Obtiene los productos registrados mediante la API.
            var productos = await _servicioProductos.ObtenerTodoAsync();

            // Obtiene los proveedores para mostrar su razón social.
            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            // Crea una relación entre el identificador y el nombre del proveedor.
            ViewBag.ProveedoresNombres = proveedores.ToDictionary(
                proveedor => proveedor.Id,
                proveedor => proveedor.RazonSocial
            );

            return View(productos);
        }


        // GET: Productos/Buscar
        // Muestra el formulario para buscar un producto.
        [HttpGet]
        public IActionResult Buscar()
        {
            ViewBag.Termino = "";
            return View(new List<Producto>());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buscar(string termino)
        {
            ViewBag.Termino = termino;

            // Obtiene los proveedores para mostrar su razón social.
            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            ViewBag.ProveedoresNombres = proveedores.ToDictionary(
                proveedor => proveedor.Id,
                proveedor => proveedor.RazonSocial
            );

            if (string.IsNullOrWhiteSpace(termino))
            {
                ViewBag.Mensaje = "Ingrese el código, nombre o categoría del producto.";
                return View(new List<Producto>());
            }

            // Realiza la búsqueda mediante la API.
            var resultados = await _servicioProductos.BuscarAsync(termino);

            if (resultados.Count == 0)
            {
                ViewBag.Mensaje = "No se encontraron productos con ese criterio.";
            }

            return View(resultados);
        }


        // GET: Productos/Actualizar/{id}
        // Busca el producto y muestra sus datos actuales.
        [HttpGet]
        public async Task<IActionResult> Actualizar(Guid id)
        {
            var producto = await _servicioProductos.ObtenerIdAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            await CargarProveedoresAsync(producto.ProveedorId);

            return View(producto);
        }

        // POST: Productos/Actualizar
        // Valida y actualiza el producto mediante la API.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(Producto producto)
        {
            if (producto.ProveedorId == Guid.Empty)
            {
                ModelState.AddModelError(
                    nameof(producto.ProveedorId),
                    "Debe seleccionar un proveedor.");
            }

            if (!ModelState.IsValid)
            {
                await CargarProveedoresAsync(producto.ProveedorId);
                return View(producto);
            }

            // Comprobar que el producto exista.
            var productoExistente =
                await _servicioProductos.ObtenerIdAsync(producto.Id);

            if (productoExistente == null)
            {
                return NotFound();
            }

            // Comprobar que el proveedor seleccionado exista.
            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            bool proveedorExiste = proveedores.Any(p =>
                p.Id == producto.ProveedorId);

            if (!proveedorExiste)
            {
                ModelState.AddModelError(
                    nameof(producto.ProveedorId),
                    "El proveedor seleccionado no existe.");

                await CargarProveedoresAsync(producto.ProveedorId);
                return View(producto);
            }

            // Comprobar que el código no pertenezca a otro producto.
            var productos = await _servicioProductos.ObtenerTodoAsync();

            bool codigoExiste = productos.Any(p =>
                p.Id != producto.Id &&
                p.CodigoProducto.Equals(
                    producto.CodigoProducto.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (codigoExiste)
            {
                ModelState.AddModelError(
                    nameof(producto.CodigoProducto),
                    "Ese código ya está registrado en otro producto.");

                await CargarProveedoresAsync(producto.ProveedorId);
                return View(producto);
            }

            bool actualizado =
                await _servicioProductos.ActualizarAsync(producto);

            if (!actualizado)
            {
                return NotFound();
            }

            TempData["Mensaje"] =
                "El producto se actualizó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Productos/Eliminar/{id}
        // Muestra los datos del producto antes de eliminarlo.

        [HttpGet]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            // Obtiene el producto seleccionado desde la API.
            var producto = await _servicioProductos.ObtenerIdAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            // Obtiene los proveedores para mostrar la razón social.
            var proveedores = await _servicioProveedores.ObtenerTodoAsync();

            ViewBag.NombreProveedor = proveedores
                .FirstOrDefault(proveedor => proveedor.Id == producto.ProveedorId)?.RazonSocial
                ?? "Proveedor no disponible";

            return View(producto);
        }


        // POST: Productos/Eliminar
        // Elimina el producto después de confirmar la operación.
        [HttpPost]
        [ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(Guid id)
        {
            bool eliminado =
                await _servicioProductos.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            TempData["Mensaje"] =
                "El producto se eliminó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // Carga los proveedores disponibles en los formularios.
        private async Task CargarProveedoresAsync(Guid? proveedorSeleccionado = null)
        {
            var proveedores =
                await _servicioProveedores.ObtenerTodoAsync();

            ViewBag.Proveedores = new SelectList(
                proveedores,
                "Id",
                "RazonSocial",
                proveedorSeleccionado);
        }
    }
}
