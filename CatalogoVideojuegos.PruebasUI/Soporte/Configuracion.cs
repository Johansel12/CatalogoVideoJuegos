namespace CatalogoVideojuegos.PruebasUI.Soporte;

/// <summary>
/// Configuración de las pruebas. Cada valor se puede cambiar con una variable de entorno
/// sin tocar el código (útil para grabar el video o ejecutar en otra máquina).
/// </summary>
public static class Configuracion
{
    /// <summary>URL donde corre la aplicación (dotnet run en CatalogoVideojuegos.API).</summary>
    public static string UrlBase =>
        (Environment.GetEnvironmentVariable("URL_BASE") ?? "http://localhost:5035").TrimEnd('/');

    public static string Usuario => Environment.GetEnvironmentVariable("USUARIO_PRUEBA") ?? "admin";

    public static string Contrasena => Environment.GetEnvironmentVariable("CONTRASENA_PRUEBA") ?? "Admin123";

    /// <summary>HEADLESS=true ejecuta Chrome sin ventana. Por defecto se ve el navegador.</summary>
    public static bool SinVentana =>
        string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Pausa en milisegundos entre pasos. Ponga PAUSA_MS=800 al grabar el video
    /// para que se aprecie cada acción.
    /// </summary>
    public static int PausaMs =>
        int.TryParse(Environment.GetEnvironmentVariable("PAUSA_MS"), out var ms) ? ms : 0;

    /// <summary>Opcional: ruta del ejecutable de Chrome (si no está en la ubicación estándar).</summary>
    public static string? RutaChrome => Environment.GetEnvironmentVariable("CHROME_BINARY");

    /// <summary>Opcional: carpeta del chromedriver. Si no se indica, Selenium Manager lo descarga solo.</summary>
    public static string? CarpetaChromeDriver => Environment.GetEnvironmentVariable("CHROMEDRIVER_DIR");

    /// <summary>Segundos máximos de espera para que aparezca un elemento o mensaje.</summary>
    public static TimeSpan Espera => TimeSpan.FromSeconds(10);
}
