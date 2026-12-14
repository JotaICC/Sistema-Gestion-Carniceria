
using AccesoDatosCarniceria.Contexto;
using AccesoDatosCarniceria.Interfaces;
using AccesoDatosCarniceria.Repositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registra los servicios de la API.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configura la conexión con SQL Server.
builder.Services.AddDbContext<CarniceriaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CarniceriaConnection")));

// Registra los repositorios mediante inyección de dependencias.
builder.Services.AddScoped<IClienteRep, ClienteRep>();
builder.Services.AddScoped<IEmpleadoRep, EmpleadoRep>();
builder.Services.AddScoped<IProductoRep, ProductoRep>();
builder.Services.AddScoped<IProveedorRep, ProveedorRep>();
builder.Services.AddScoped<IFacturaRep, FacturaRep>();

var app = builder.Build();

// Configura la documentación de la API.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configura las rutas y los controladores.
app.UseAuthorization();
app.MapControllers();

// Habilita Swagger.
app.UseSwagger();
app.UseSwaggerUI();

app.Run();
