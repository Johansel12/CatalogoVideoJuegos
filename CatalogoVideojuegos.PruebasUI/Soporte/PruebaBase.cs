using System.Diagnostics;
using System.Text.Json;
using CatalogoVideojuegos.PruebasUI.Paginas;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CatalogoVideojuegos.PruebasUI.Soporte;

/// <summary>
/// Clase base de todas las pruebas: abre Chrome antes de cada prueba y, al terminar,
/// toma la captura de pantalla automáticamente y registra el resultado en el reporte HTML.
/// </summary>
public abstract class PruebaBase
{
    protected IWebDriver Driver = null!;
    private bool _navegadorAbierto;
    protected LoginPagina Login = null!;
    protected CatalogoPagina Catalogo = null!;
    private Stopwatch _cronometro = null!;

    /// <summary>Historia de usuario que cubre la clase de pruebas.</summary>
    protected abstract string HistoriaUsuario { get; }

    [SetUp]
    public void AbrirNavegador()
    {
        _navegadorAbierto = false;
        _cronometro = Stopwatch.StartNew();
        var opciones = new ChromeOptions();
        opciones.AddArgument("--window-size=1366,900");
        opciones.AddArgument("--lang=es");
        opciones.AddUserProfilePreference("credentials_enable_service", false);
        opciones.AddUserProfilePreference("profile.password_manager_enabled", false);
        opciones.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        if (Configuracion.SinVentana)
        {
            opciones.AddArgument("--headless=new");
            opciones.AddArgument("--no-sandbox");
            opciones.AddArgument("--disable-dev-shm-usage");
        }

        if (!string.IsNullOrWhiteSpace(Configuracion.RutaChrome))
            opciones.BinaryLocation = Configuracion.RutaChrome;

        Driver = string.IsNullOrWhiteSpace(Configuracion.CarpetaChromeDriver)
            ? new ChromeDriver(opciones)
            : new ChromeDriver(Configuracion.CarpetaChromeDriver, opciones);

        _navegadorAbierto = true;
        Login = new LoginPagina(Driver);
        Catalogo = new CatalogoPagina(Driver);
    }

    [TearDown]
    public void CerrarNavegador()
    {
        _cronometro.Stop();
        var contexto = TestContext.CurrentContext;
        string? captura = null;

        if (_navegadorAbierto)
            captura = TomarCapturaYCerrar(contexto.Test.Name);

        var categorias = contexto.Test.Properties["Category"].Cast<string>().ToList();
        var tipo = categorias.FirstOrDefault() ?? TipoPrueba.CaminoFeliz;
        var descripcion = contexto.Test.Properties.Get("Description") as string ?? contexto.Test.Name;
        var exitosa = contexto.Result.Outcome.Status == TestStatus.Passed;

        ReporteHtml.Agregar(new ResultadoPrueba(
            HistoriaUsuario,
            tipo,
            contexto.Test.Name,
            descripcion,
            exitosa,
            exitosa ? null : contexto.Result.Message,
            _cronometro.Elapsed,
            captura));
    }

    /// <summary>
    /// Toma la captura de pantalla automática del escenario y cierra Chrome.
    /// Devuelve el nombre del archivo PNG, o null si no se pudo tomar.
    /// </summary>
    private string? TomarCapturaYCerrar(string nombrePrueba)
    {
        try
        {
            // Si quedó un diálogo de confirmación abierto, se cierra para poder tomar la captura
            try { Driver.SwitchTo().Alert().Dismiss(); } catch (NoAlertPresentException) { }

            var archivo = $"{NombreArchivo(nombrePrueba)}.png";
            var ruta = Path.Combine(ReporteHtml.CarpetaCapturas, archivo);
            ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(ruta);
            TestContext.AddTestAttachment(ruta);
            return archivo;
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"No se pudo tomar la captura: {ex.Message}");
            return null;
        }
        finally
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }

    /// <summary>Convierte el nombre de la prueba (con parámetros) en un nombre de archivo válido.</summary>
    private static string NombreArchivo(string nombrePrueba)
    {
        var limpio = new string(nombrePrueba
            .Select(c => char.IsLetterOrDigit(c) || c == '_' ? c : '_')
            .ToArray());
        while (limpio.Contains("__")) limpio = limpio.Replace("__", "_");
        return limpio.Trim('_');
    }

    // ---------- Utilidades para preparar datos ----------

    /// <summary>Genera un nombre único para no chocar con datos de ejecuciones anteriores.</summary>
    protected static string NombreUnico(string prefijo) =>
        $"{prefijo} {DateTime.Now:HHmmss}{Random.Shared.Next(100, 999)}";

    /// <summary>Inicia sesión con el usuario de prueba y espera a que cargue el catálogo.</summary>
    protected void IniciarSesionValida()
    {
        Login.Abrir();
        Login.Ingresar(Configuracion.Usuario, Configuracion.Contrasena);
        Catalogo.EsperarQueCargue();
    }

    /// <summary>
    /// Crea un registro directamente con la API (usando la sesión del navegador).
    /// Sirve para preparar datos rápido en las pruebas de editar y eliminar.
    /// </summary>
    protected int CrearPorApi(string endpoint, object datos)
    {
        const string script = """
            const callback = arguments[arguments.length - 1];
            fetch(arguments[0], {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: arguments[1]
            })
            .then(r => r.text().then(t => callback(r.status + '|' + t)))
            .catch(e => callback('0|' + e));
            """;

        var resultado = (string)((IJavaScriptExecutor)Driver)
            .ExecuteAsyncScript(script, endpoint, JsonSerializer.Serialize(datos));
        var partes = resultado.Split('|', 2);
        Assert.That(partes[0], Is.EqualTo("201"), $"No se pudo preparar el dato en {endpoint}: {partes[1]}");

        using var json = JsonDocument.Parse(partes[1]);
        return json.RootElement.GetProperty("id").GetInt32();
    }

    /// <summary>Elimina un registro directamente con la API (limpieza de datos de prueba).</summary>
    protected void EliminarPorApi(string endpoint, int id)
    {
        const string script = """
            const callback = arguments[arguments.length - 1];
            fetch(arguments[0], { method: 'DELETE' }).then(r => callback(r.status)).catch(() => callback(0));
            """;
        ((IJavaScriptExecutor)Driver).ExecuteAsyncScript(script, $"{endpoint}/{id}");
    }
}
