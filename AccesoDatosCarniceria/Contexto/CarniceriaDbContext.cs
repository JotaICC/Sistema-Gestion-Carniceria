
using Microsoft.EntityFrameworkCore;
using ModeloCarniceria;

namespace AccesoDatosCarniceria.Contexto
{
    // Contexto que permite trabajar con la base de datos.
    public class CarniceriaDbContext : DbContext
    {
        // Recibe la configuración de conexión a SQL Server.
        public CarniceriaDbContext(
            DbContextOptions<CarniceriaDbContext> options)
            : base(options)
        {
        }

        // Representa las tablas principales de la base de datos.
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }

        // Configura la relación entre las clases y las tablas.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configura la herencia de Persona.
            modelBuilder.Entity<Persona>()
                .UseTpcMappingStrategy();

            // Relaciona las clases con sus tablas
            // y configura los identificadores por tabla.
            modelBuilder.Entity<Cliente>()
                .ToTable("Clientes", tabla =>
                    tabla.Property(c => c.Id)
                        .HasColumnName("ClienteId"));

            modelBuilder.Entity<Empleado>()
                .ToTable("Empleados", tabla =>
                    tabla.Property(e => e.Id)
                        .HasColumnName("EmpleadoId"));

            // Configura la clave primaria de la clase Persona.
            modelBuilder.Entity<Persona>()
                .HasKey(p => p.Id);

            // Configura las claves primarias de las demás entidades.
            modelBuilder.Entity<Producto>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Proveedor>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Factura>()
                .HasKey(f => f.Id);

            modelBuilder.Entity<DetalleFactura>()
                .HasKey(d => d.Id);

            // Configura los nombres de las claves primarias.
            modelBuilder.Entity<Producto>()
                .Property(p => p.Id)
                .HasColumnName("ProductoId");

            modelBuilder.Entity<Proveedor>()
                .Property(p => p.Id)
                .HasColumnName("ProveedorId");

            modelBuilder.Entity<Factura>()
                .Property(f => f.Id)
                .HasColumnName("FacturaId");

            modelBuilder.Entity<DetalleFactura>()
                .Property(d => d.Id)
                .HasColumnName("DetalleFacturaId");

            // Configura las propiedades heredadas de Persona en Clientes.
            modelBuilder.Entity<Cliente>()
                .Property(c => c.Identificacion)
                .HasColumnName("Identificacion");

            modelBuilder.Entity<Cliente>()
                .Property(c => c.Nombre)
                .HasColumnName("Nombre");

            modelBuilder.Entity<Cliente>()
                .Property(c => c.PrimerApellido)
                .HasColumnName("PrimerApellido");

            modelBuilder.Entity<Cliente>()
                .Property(c => c.SegundoApellido)
                .HasColumnName("SegundoApellido");

            modelBuilder.Entity<Cliente>()
                .Property(c => c.FechaNacimiento)
                .HasColumnName("FechaNacimiento");

            // Configura las propiedades heredadas de Persona en Empleados.
            modelBuilder.Entity<Empleado>()
                .Property(e => e.Identificacion)
                .HasColumnName("Identificacion");

            modelBuilder.Entity<Empleado>()
                .Property(e => e.Nombre)
                .HasColumnName("Nombre");

            modelBuilder.Entity<Empleado>()
                .Property(e => e.PrimerApellido)
                .HasColumnName("PrimerApellido");

            modelBuilder.Entity<Empleado>()
                .Property(e => e.SegundoApellido)
                .HasColumnName("SegundoApellido");

            modelBuilder.Entity<Empleado>()
                .Property(e => e.FechaNacimiento)
                .HasColumnName("FechaNacimiento");

            // Convierte el tipo de identificación de los clientes.
            modelBuilder.Entity<Cliente>()
                .Property(c => c.TipoIdentificacion)
                .HasColumnName("TipoIdentificacionId")
                .HasConversion(
                    tipo => tipo == "Cédula" ? 1 :
                            tipo == "DIMEX" ? 2 : 3,
                    id => id == 1 ? "Cédula" :
                          id == 2 ? "DIMEX" : "Pasaporte"
                );

            // Convierte el tipo de identificación de los empleados.
            modelBuilder.Entity<Empleado>()
                .Property(e => e.TipoIdentificacion)
                .HasColumnName("TipoIdentificacionId")
                .HasConversion(
                    tipo => tipo == "Cédula" ? 1 :
                            tipo == "DIMEX" ? 2 : 3,
                    id => id == 1 ? "Cédula" :
                          id == 2 ? "DIMEX" : "Pasaporte"
                );

            // Configura el salario y la fecha de ingreso.
            modelBuilder.Entity<Empleado>()
                .Property(e => e.SalarioMensual)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Empleado>()
                .Property(e => e.FechaIngreso)
                .HasColumnType("date");

            // Convierte el área de trabajo en su identificador.
            modelBuilder.Entity<Empleado>()
                .Property(e => e.AreaTrabajo)
                .HasColumnName("AreaTrabajoId")
                .HasConversion(
                    area => area == "Administración" ? 1 :
                            area == "Ventas y Caja" ? 2 :
                            area == "Corte y Preparación" ? 3 :
                            area == "Bodega e Inventario" ? 4 :
                            area == "Distribución" ? 5 : 6,
                    id => id == 1 ? "Administración" :
                          id == 2 ? "Ventas y Caja" :
                          id == 3 ? "Corte y Preparación" :
                          id == 4 ? "Bodega e Inventario" :
                          id == 5 ? "Distribución" : "Limpieza"
                );

            // Convierte el tipo de jornada en su identificador.
            modelBuilder.Entity<Empleado>()
                .Property(e => e.TipoJornada)
                .HasColumnName("TipoJornadaId")
                .HasConversion(
                    jornada => jornada == "Mañana" ? 1 :
                               jornada == "Tarde" ? 2 : 3,
                    id => id == 1 ? "Mañana" :
                          id == 2 ? "Tarde" : "Mixto"
                );

            // Convierte el puesto en su identificador.
            modelBuilder.Entity<Empleado>()
                .Property(e => e.Puesto)
                .HasColumnName("PuestoId")
                .HasConversion(
                    puesto => puesto == "Administrador" ? 1 :
                              puesto == "Asistente administrativo" ? 2 :
                              puesto == "Cajero" ? 3 :
                              puesto == "Vendedor" ? 4 :
                              puesto == "Servicio al cliente" ? 5 :
                              puesto == "Carnicero" ? 6 :
                              puesto == "Despostador" ? 7 :
                              puesto == "Empacador" ? 8 :
                              puesto == "Bodeguero" ? 9 :
                              puesto == "Auxiliar de inventario" ? 10 :
                              puesto == "Conductor" ? 11 :
                              puesto == "Ayudante de distribución" ? 12 :
                              puesto == "Personal de limpieza" ? 13 : 0,
                    id => id == 1 ? "Administrador" :
                          id == 2 ? "Asistente administrativo" :
                          id == 3 ? "Cajero" :
                          id == 4 ? "Vendedor" :
                          id == 5 ? "Servicio al cliente" :
                          id == 6 ? "Carnicero" :
                          id == 7 ? "Despostador" :
                          id == 8 ? "Empacador" :
                          id == 9 ? "Bodeguero" :
                          id == 10 ? "Auxiliar de inventario" :
                          id == 11 ? "Conductor" :
                          id == 12 ? "Ayudante de distribución" :
                          id == 13 ? "Personal de limpieza" :
                          string.Empty
                );

            // Configura la tabla Productos.
            modelBuilder.Entity<Producto>()
                .ToTable("Productos");

            // Relaciona cada producto con su proveedor.
            modelBuilder.Entity<Producto>()
                .HasOne<Proveedor>()
                .WithMany()
                .HasForeignKey(p => p.ProveedorId);

            // Configura el código del producto.
            modelBuilder.Entity<Producto>()
                .Property(p => p.CodigoProducto)
                .HasColumnType("varchar(30)");

            // Configura el nombre del producto.
            modelBuilder.Entity<Producto>()
                .Property(p => p.NombreProducto)
                .HasColumnType("varchar(50)");

            // Convierte la categoría al identificador del catálogo SQL.
            modelBuilder.Entity<Producto>()
                .Property(p => p.CategoriaProducto)
                .HasColumnName("CategoriaProductoId")
                .HasConversion(
                    categoria => (int)categoria + 1,
                    id => (CategoriaProducto)(id - 1)
                );

            // Convierte la unidad de medida al identificador del catálogo SQL.
            modelBuilder.Entity<Producto>()
                .Property(p => p.UnidadMedida)
                .HasColumnName("UnidadMedidaId")
                .HasConversion(
                    unidad => (int)unidad + 1,
                    id => (UnidadMedida)(id - 1)
                );

            // Configura el precio de venta.
            modelBuilder.Entity<Producto>()
                .Property(p => p.PrecioUnidad)
                .HasColumnType("decimal(10,2)");

            // Configura las existencias actuales.
            modelBuilder.Entity<Producto>()
                .Property(p => p.ExistenciaActual)
                .HasColumnType("decimal(10,3)");

            // Configura las existencias mínimas.
            modelBuilder.Entity<Producto>()
                .Property(p => p.ExistenciaMinima)
                .HasColumnType("decimal(10,3)");

            // Configura la tabla Proveedores.
            modelBuilder.Entity<Proveedor>()
                .ToTable("Proveedores");

            // Configura la identificación del proveedor.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.Identificacion)
                .HasColumnType("varchar(20)");

            // Configura la razón social.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.RazonSocial)
                .HasColumnType("varchar(100)");

            // Configura el nombre de la persona de contacto.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.NombrePersonaContacto)
                .HasColumnType("varchar(100)");

            // Configura el teléfono.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.Telefono)
                .HasColumnType("varchar(8)");

            // Configura el correo electrónico.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.Email)
                .HasColumnType("varchar(254)");

            // Convierte el tipo de identificación en su identificador SQL.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.TipoIdentificacion)
                .HasColumnName("TipoIdentificacionProveedorId")
                .HasConversion(
                    tipo => tipo == "Cédula nacional" ? 1 :
                            tipo == "Cédula jurídica" ? 2 : 3,
                    id => id == 1 ? "Cédula nacional" :
                          id == 2 ? "Cédula jurídica" : "DIMEX"
                );

            // Convierte el tipo de suministro en su identificador SQL.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.TipoSuministro)
                .HasColumnName("TipoSuministroId")
                .HasConversion(
                    tipo => (int)tipo + 1,
                    id => (TipoSuministro)(id - 1)
                );

            // Convierte la frecuencia de entrega en su identificador SQL.
            modelBuilder.Entity<Proveedor>()
                .Property(p => p.FrecuenciaEntrega)
                .HasColumnName("FrecuenciaEntregaId")
                .HasConversion(
                    frecuencia => (int)frecuencia + 1,
                    id => (FrecuenciaEntrega)(id - 1)
                );

            // Configura la tabla Facturas.
            modelBuilder.Entity<Factura>()
                .ToTable("Facturas");

            // Configura el número de factura.
            modelBuilder.Entity<Factura>()
                .Property(f => f.NumeroFactura)
                .HasColumnType("varchar(30)");

            // Configura la fecha y hora de emisión.
            modelBuilder.Entity<Factura>()
                .Property(f => f.FechaHora)
                .HasColumnType("datetime2");

            // Convierte el método de pago a su identificador del catálogo SQL.
            modelBuilder.Entity<Factura>()
                .Property(f => f.MetodoPago)
                .HasColumnName("MetodoPagoId")
                .HasConversion(
                    metodo => (int)metodo + 1,
                    id => (MetodoPago)(id - 1)
                );

            // Convierte el estado a su identificador del catálogo SQL.
            modelBuilder.Entity<Factura>()
                .Property(f => f.Estado)
                .HasColumnName("EstadoFacturaId")
                .HasConversion(
                    estado => (int)estado + 1,
                    id => (EstadoFactura)(id - 1)
                );

            // Configura los importes de la factura.
            modelBuilder.Entity<Factura>()
                .Property(f => f.Subtotal)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Factura>()
                .Property(f => f.MontoDescuento)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Factura>()
                .Property(f => f.BaseGravable)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Factura>()
                .Property(f => f.IVA)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Factura>()
                .Property(f => f.Total)
                .HasColumnType("decimal(12,2)");

            // Relaciona la factura con el cliente.
            modelBuilder.Entity<Factura>()
                .HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(f => f.ClienteId);

            // Relaciona la factura con el empleado.
            modelBuilder.Entity<Factura>()
                .HasOne<Empleado>()
                .WithMany()
                .HasForeignKey(f => f.EmpleadoId);

            // Una factura puede tener varios detalles.
            modelBuilder.Entity<Factura>()
                .HasMany(f => f.Detalles)
                .WithOne()
                .HasForeignKey(d => d.FacturaId);

            // Configura la tabla DetallesFactura.
            modelBuilder.Entity<DetalleFactura>()
                .ToTable("DetallesFactura");

            // Convierte la unidad de medida a su identificador SQL.
            modelBuilder.Entity<DetalleFactura>()
                .Property(d => d.UnidadMedida)
                .HasColumnName("UnidadMedidaId")
                .HasConversion(
                    unidad => (int)unidad + 1,
                    id => (UnidadMedida)(id - 1)
                );

            // Relaciona cada detalle con su producto.
            modelBuilder.Entity<DetalleFactura>()
                .HasOne<Producto>()
                .WithMany()
                .HasForeignKey(d => d.ProductoId);

            // Configura la precisión del porcentaje de descuento.
            modelBuilder.Entity<Factura>()
                .Property(f => f.PorcentajeDescuento)
                .HasPrecision(5, 2);

            // Configura la precisión de la cantidad de productos.
            modelBuilder.Entity<DetalleFactura>()
                .Property(d => d.Cantidad)
                .HasPrecision(10, 3);

            // Configura la precisión del precio unitario.
            modelBuilder.Entity<DetalleFactura>()
                .Property(d => d.PrecioUnitario)
                .HasPrecision(12, 2);
        }
    }
}
