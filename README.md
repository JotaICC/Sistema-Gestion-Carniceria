# Sistema de Gestión de Carnicería

## Descripción

Sistema de gestión comercial desarrollado como proyecto académico utilizando C# y ASP.NET Core. Su objetivo es centralizar y facilitar la administración de las operaciones de una carnicería mediante una aplicación web y una API REST.

La solución está organizada en cuatro proyectos principales, con responsabilidades diferenciadas para la interfaz de usuario, los servicios de API, el acceso a datos y los modelos compartidos.

## Arquitectura del proyecto

- **WebApplicationCarniceria:** aplicación web desarrollada con ASP.NET Core MVC. Se comunica con la API mediante `HttpClient`.
- **WebApiCarniceria:** API REST encargada de recibir y procesar las solicitudes HTTP.
- **AccesoDatosCarniceria:** capa de acceso a datos mediante Entity Framework Core y SQL Server.
- **ModeloCarniceria:** biblioteca que contiene las clases y modelos compartidos por los proyectos.

La comunicación entre la aplicación MVC y la API utiliza solicitudes HTTP mediante los métodos GET, POST, PUT y DELETE.

## Tecnologías utilizadas

### Lenguaje y plataforma
- C#
- .NET 10
- ASP.NET Core MVC
- ASP.NET Core Web API

### Acceso a datos
- Entity Framework Core 10
- SQL Server

### Documentación de API
- OpenAPI
- Swagger / Swashbuckle.AspNetCore 10.3.1

### Herramientas de desarrollo
- Visual Studio
- Visual Studio Code
- Git
- GitHub

## Funcionalidades principales

El sistema contempla módulos para la gestión de:

- Clientes.
- Empleados.
- Productos.
- Proveedores.
- Facturación.
- Consultas y reportes de ventas.

## Capturas de pantalla

### Pantalla principal
Vista general de la aplicación y sus módulos de gestión.

![Pantalla principal](Documentation/Screenshots/01-pantalla-principal.png)

### Gestión de productos
Consulta de productos, precios, proveedores y control de existencias.

![Gestión de productos](Documentation/Screenshots/02-gestion-productos.png)

### Detalle de factura
Visualización de los productos vendidos, importes, impuestos y total de la factura.

![Detalle de factura](Documentation/Screenshots/03-detalle-factura.png)

### Registro de productos
Formulario para registrar productos, categorías, proveedores y existencias.

![Registro de productos](Documentation/Screenshots/04-registro-producto.png)

## Base de datos

El proyecto utiliza SQL Server como sistema de gestión de bases de datos.

El script SQL se encuentra en:

`Database/BaseDatos_Carniceria_Final.sql`

Para ejecutar la solución es necesario configurar la cadena de conexión de SQL Server utilizada por la API.

## Configuración y ejecución local

### Requisitos
- .NET 10 SDK.
- SQL Server.
- Visual Studio compatible con .NET 10.

### Pasos para ejecutar el proyecto

1. Clonar este repositorio.
2. Abrir `MVC_Web_Carniceria.slnx` con Visual Studio.
3. Ejecutar el script SQL incluido para crear la base de datos.
4. Configurar la cadena de conexión de SQL Server.
5. Restaurar los paquetes NuGet.
6. Iniciar el proyecto `WebApiCarniceria`.
7. Verificar que la API esté disponible en `http://localhost:5202/`.
8. Iniciar el proyecto `WebApplicationCarniceria`.

**Nota:** La aplicación MVC utiliza `HttpClient` para comunicarse con la API REST. Actualmente, la dirección base de la API está configurada en `Program.cs` mediante `http://localhost:5202/`. Si se utiliza otro puerto, será necesario actualizar esa configuración.

## Contexto académico

Proyecto desarrollado en el contexto académico como parte del proceso de formación en Ingeniería Informática.

La documentación incluye una declaración sobre el uso de herramientas de inteligencia artificial como apoyo durante el proceso de desarrollo.

## Autoría

**Isaac Castillo Cordero**

Ingeniería Informática | UNED, Costa Rica