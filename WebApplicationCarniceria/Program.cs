
using WebApplicationCarniceria.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configura la comunicación entre MVC y la API de clientes.
builder.Services.AddHttpClient<IServicioClientes, ServicioClientes>(cliente =>
{
    cliente.BaseAddress = new Uri("http://localhost:5202/");
});

// Configura la comunicación entre MVC y la API de empleados.
builder.Services.AddHttpClient<IServicioEmpleados, ServicioEmpleados>(cliente =>
{
    cliente.BaseAddress = new Uri("http://localhost:5202/");
});

// Configura la comunicación entre MVC y la API de proveedores.
builder.Services.AddHttpClient<IServicioProveedores, ServicioProveedores>(cliente =>
{
    cliente.BaseAddress = new Uri("http://localhost:5202/");
});

// Configura la comunicación entre MVC y la API de productos.
builder.Services.AddHttpClient<IServicioProductos, ServicioProductos>(cliente =>
{
    cliente.BaseAddress = new Uri("http://localhost:5202/");
});

// Configura la comunicación entre MVC y la API de facturas.
builder.Services.AddHttpClient<IServicioFacturas, ServicioFacturas>(cliente =>
{
    cliente.BaseAddress = new Uri("http://localhost:5202/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
