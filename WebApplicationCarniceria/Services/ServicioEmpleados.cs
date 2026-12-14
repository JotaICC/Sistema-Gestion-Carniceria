
using ModeloCarniceria;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Net;
using System;
using System.Threading.Tasks;

namespace WebApplicationCarniceria.Services
{
    // Clase que se comunica con la API para gestionar los empleados.
    public class ServicioEmpleados : IServicioEmpleados
    {
        // Objeto que permite enviar solicitudes HTTP a la API.
        private readonly HttpClient _httpEmpleado;

        // Constructor: recibe el HttpEmpleado y lo guarda para utilizarlo.
        public ServicioEmpleados(HttpClient httpEmpleado)
        {
            _httpEmpleado = httpEmpleado;
        }

        // Obtiene todos los empleados registrados en la API.
        public async Task<IReadOnlyCollection<Empleado>> ObtenerTodoAsync()
        {
            // Solicita la lista de empleados mediante GET.
            var empleados = await _httpEmpleado.GetFromJsonAsync<List<Empleado>>(
                "api/empleados");

            // Si no se reciben emlpleados, devuelve una lista vacía.
            return empleados ?? new List<Empleado>();
        }

        // Busca  un empleado por su identificador único.
        public async Task<Empleado?> ObtenerIdAsync(Guid id)
        {
            // Solicita a la API el empleado que tiene ese Id.
            var empleado = await _httpEmpleado.GetFromJsonAsync<Empleado>(
                $"api/empleados/{id}");

            // Devuelve el empleado encontrado.
            return empleado;
        }

        // Busca empleados utilizando un texto como criterio.
        public async Task<IReadOnlyCollection<Empleado>> BuscarAsync(string? searchText)
        {
            // Convierte el texto para que pueda enviarse correctamente en la URL.
            var termino = Uri.EscapeDataString(searchText ?? string.Empty);

            // Solicita a la API los empleados que coinciden con la búsqueda.
            var empleados = await _httpEmpleado.GetFromJsonAsync<List<Empleado>>(
                $"api/empleados/buscar?termino={termino}");

            // Si no se reciben resultados, devuelve una lista vacía.
            return empleados ?? new List<Empleado>();
        }

        // Registra un empleado nuevo mediante la API.
        public async Task<Empleado> CrearAsync(Empleado empleado)
        {
            // Elimina espacios al inicio y al final de los textos.
            empleado.Nombre = empleado.Nombre.Trim();
            empleado.PrimerApellido = empleado.PrimerApellido.Trim();
            empleado.SegundoApellido = empleado.SegundoApellido.Trim();
            empleado.Identificacion = empleado.Identificacion.Trim();
            empleado.AreaTrabajo = empleado.AreaTrabajo.Trim();
            empleado.Puesto = empleado.Puesto.Trim();
            empleado.TipoJornada = empleado.TipoJornada.Trim();

            // Envía los datos del empleado mediante una solicitud POST.
            var resp = await _httpEmpleado.PostAsJsonAsync(
                "api/empleados", empleado);

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Lee el empleado que devuelve la API.
            var empleadoCreado = await resp.Content.ReadFromJsonAsync<Empleado>();

            // Devuelve el empleado creado o genera un error si no hay respuesta.
            return empleadoCreado ?? throw new InvalidOperationException(
                "La API no ha devuelto el empleado creado");
        }

        // Actualiza los datos de un empleado existente.

        public async Task<bool> ActualizarAsync(Empleado empleado)
        {
            // Elimina espacios al inicio y al final de los textos.
            empleado.Nombre = empleado.Nombre.Trim();
            empleado.PrimerApellido = empleado.PrimerApellido.Trim();
            empleado.SegundoApellido = empleado.SegundoApellido.Trim();
            empleado.Identificacion = empleado.Identificacion.Trim();
            empleado.SalarioMensual = empleado.SalarioMensual;
            empleado.AreaTrabajo = empleado.AreaTrabajo.Trim();
            empleado.Puesto = empleado.Puesto.Trim();
            empleado.TipoJornada = empleado.TipoJornada.Trim();

            // Envía los datos modificados a la API mediante PUT.
            var resp = await _httpEmpleado.PutAsJsonAsync(
                $"api/empleados/{empleado.Id}", empleado);

            // Si el empleado no existe, devuelve false.
            if (resp.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Indica que la actualización se realizó correctamente.
            return true;
        }


        // Elimina un empleado utilizando su identificador.
        public async Task<bool> EliminarAsync(Guid Id)
        {
            // Envía una solicitud DELETE a la API con el Id del empleado.
            var resp = await _httpEmpleado.DeleteAsync(
                $"api/empleados/{Id}");

            // Si el empleado no existe, devuelve false.
            if (resp.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            // Comprueba si la solicitud fue exitosa.
            resp.EnsureSuccessStatusCode();

            // Devuelve true si la solicitud de eliminación se completó correctamente.
            return true;
        }
    }
}
