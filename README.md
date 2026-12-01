# Catálogo de Videojuegos

Proyecto CRUD desarrollado en **ASP.NET Core 8 (C#)** para la Tarea 3 de Programación III (ITLA),
aplicando la metodología **Git Flow**. En la Tarea 4 se le agregó **inicio de sesión** y
**pruebas automatizadas con Selenium WebDriver (C# + NUnit)**.

**Autor:** Johansel Beltre de León · Matrícula 2025-1877

## Tecnologías

- ASP.NET Core 8 Web API (controladores)
- Persistencia en archivos JSON (no requiere instalar base de datos)
- Interfaz web en HTML, CSS y JavaScript (carpeta `wwwroot`)

## Cómo ejecutar

Requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
cd CatalogoVideojuegos.API
dotnet run
```

Luego abrir <http://localhost:5035> en el navegador.

**Credenciales:** usuario `admin` · contraseña `Admin123` (se cambian en `appsettings.json`, sección `Autenticacion`).

## Pruebas automatizadas (Tarea 4)

Proyecto `CatalogoVideojuegos.PruebasUI`: **25 casos de prueba** con Selenium WebDriver en C# (NUnit),
organizados por historia de usuario y con los tres tipos de prueba por flujo.

| Historia de usuario | Camino feliz | Negativas | Límites |
|---|---|---|---|
| HU-01 Iniciar sesión | 1 | 3 | 3 |
| HU-02 Registrar plataforma | 1 | 2 | 4 |
| HU-03 Consultar plataformas | 1 | 1 | 1 |
| HU-04 Editar plataforma | 1 | 1 | 2 |
| HU-05 Eliminar plataforma | 1 | 2 | 1 |

Requisitos: .NET 8 SDK y Google Chrome. El driver de Chrome lo descarga Selenium Manager automáticamente.

```bash
# Terminal 1: levantar la aplicación
cd CatalogoVideojuegos.API
dotnet run

# Terminal 2: ejecutar las pruebas (desde la raíz del repositorio)
dotnet test CatalogoVideojuegos.PruebasUI
```

También se pueden ejecutar desde el **Explorador de pruebas** de Visual Studio.

Al terminar se generan automáticamente:

- `Reportes/reporte-pruebas.html` → reporte HTML con el resultado de cada escenario.
- `Reportes/capturas/*.png` → una captura de pantalla automática por cada escenario de prueba.

Variables de entorno opcionales:

| Variable | Uso | Valor por defecto |
|---|---|---|
| `PAUSA_MS` | Pausa entre pasos (útil para grabar el video), ej. `800` | `0` |
| `HEADLESS` | `true` para ejecutar Chrome sin ventana | `false` |
| `URL_BASE` | URL de la aplicación | `http://localhost:5035` |

Filtrar por tipo de prueba: `dotnet test CatalogoVideojuegos.PruebasUI --filter "TestCategory=Prueba negativa"`

Estructura del proyecto de pruebas:

```
CatalogoVideojuegos.PruebasUI/
├── Paginas/   Page Objects (LoginPagina, CatalogoPagina)
├── Pruebas/   Una clase por historia de usuario (HU01 ... HU05)
└── Soporte/   Clase base (Chrome, capturas), configuración y generador del reporte HTML
```

Las historias de usuario con sus criterios de aceptación y rechazo están documentadas en el tablero
de Azure DevOps / Jira del proyecto.

## Estructura

```
CatalogoVideojuegos.API/
├── Controllers/   Endpoints REST
├── Data/          Repositorio genérico (JSON)
├── Dtos/          Objetos de entrada y salida
├── Exceptions/    Excepciones del negocio
├── Middleware/    Manejo centralizado de errores
├── Models/        Entidades
├── Services/      Lógica de negocio
└── wwwroot/       Interfaz web
```

## Flujo de trabajo (Git Flow)

| Rama | Propósito |
|------|-----------|
| `main` | Código estable en producción |
| `develop` | Integración de nuevas funcionalidades |
| `qa` | Pruebas de calidad antes de pasar a `main` |
| `feature/*` | Desarrollo de cada funcionalidad |
| `hotfix/*` | Correcciones urgentes sobre producción |
| `feature/login` | Inicio de sesión (Tarea 4) |
| `feature/pruebas-selenium` | Pruebas automatizadas con Selenium (Tarea 4) |
