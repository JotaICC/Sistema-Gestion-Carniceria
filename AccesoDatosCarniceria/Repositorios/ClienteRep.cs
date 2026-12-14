
using AccesoDatosCarniceria.Contexto;
using AccesoDatosCarniceria.Interfaces;
using Microsoft.EntityFrameworkCore;
using ModeloCarniceria;
using System.Diagnostics;

namespace AccesoDatosCarniceria.Repositorios
{
    // Implementa las operaciones de acceso a datos para los clientes.
    public class ClienteRep : IClienteRep
    {
        // Almacena el contexto que permite comunicarse con la base de datos.
        private readonly CarniceriaDbContext _contexto;

        // Recibe el contexto mediante inyección de dependencias.
        public ClienteRep(CarniceriaDbContext contexto)
        {
            _contexto = contexto;
        }

        // Obtiene todos los clientes registrados en la base de datos.
        // AsNoTracking mejora el rendimiento cuando los datos solo se consultan.
        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            var consulta = _contexto.Clientes
                .AsNoTracking();

            Console.WriteLine(consulta.ToQueryString());

            return await consulta.ToListAsync();
        }

        // Busca un cliente utilizando su identificador único.
        // Retorna null si no encuentra ningún registro.
        public async Task<Cliente?> ObtenerPorIdAsync(Guid id)
        {
            return await _contexto.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Busca un cliente mediante su número de identificación.
        public async Task<Cliente?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _contexto.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }

        // Registra un nuevo cliente en la base de datos.
        public async Task AgregarAsync(Cliente cliente)
        {
            await _contexto.Clientes.AddAsync(cliente);
            await _contexto.SaveChangesAsync();
        }

        // Actualiza los datos de un cliente existente.
        public async Task ActualizarAsync(Cliente cliente)
        {
            _contexto.Clientes.Update(cliente);
            await _contexto.SaveChangesAsync();
        }

        // Busca y elimina un cliente utilizando su identificador.
        // Si no existe, no realiza ninguna operación.
        public async Task EliminarAsync(Guid id)
        {
            var cliente = await _contexto.Clientes
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente != null)
            {
                _contexto.Clientes.Remove(cliente);
                await _contexto.SaveChangesAsync();
            }
        }
        // Verifica si existen facturas registradas para el cliente.
        public async Task<bool> TieneFacturasAsociadasAsync(Guid id)
        {
            return await _contexto.Facturas
                .AnyAsync(f => f.ClienteId == id);
        }
    }
}
