using CatalogoVideojuegos.PruebasUI.Soporte;

// Está en el espacio de nombres raíz para que aplique a TODAS las pruebas del proyecto.
namespace CatalogoVideojuegos.PruebasUI;

/// <summary>
/// Se ejecuta una sola vez antes y después de todas las pruebas.
/// Verifica que la aplicación esté corriendo y, al final, genera el reporte HTML.
/// </summary>
[SetUpFixture]
public class ConfiguracionGlobal
{
    [OneTimeSetUp]
    public async Task AntesDeTodo()
    {
        ReporteHtml.Iniciar();

        using var cliente = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        try
        {
            var respuesta = await cliente.GetAsync($"{Configuracion.UrlBase}/api/estado");
            respuesta.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Assert.Fail(
                $"La aplicación no responde en {Configuracion.UrlBase}. " +
                $"Ejecute primero: cd CatalogoVideojuegos.API && dotnet run. Detalle: {ex.Message}");
        }
    }

    [OneTimeTearDown]
    public void DespuesDeTodo()
    {
        var ruta = ReporteHtml.Generar();
        TestContext.Progress.WriteLine($"Reporte HTML generado en: {ruta}");
    }
}
