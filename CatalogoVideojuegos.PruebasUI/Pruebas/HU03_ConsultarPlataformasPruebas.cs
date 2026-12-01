using CatalogoVideojuegos.PruebasUI.Soporte;

namespace CatalogoVideojuegos.PruebasUI.Pruebas;

/// <summary>
/// HU-03: Como administrador quiero ver el listado de plataformas registradas
/// para consultar rápidamente su información.
/// </summary>
[TestFixture]
public class HU03_ConsultarPlataformasPruebas : PruebaBase
{
    protected override string HistoriaUsuario => Historia.HU03;

    [Test, Category(TipoPrueba.CaminoFeliz)]
    [Description("El listado muestra ID, nombre, fabricante y año de cada plataforma")]
    public void Consultar_PlataformaRegistrada_SeMuestraConSusDatos()
    {
        IniciarSesionValida();
        var nombre = NombreUnico("Listado");
        var id = CrearPorApi("/api/plataformas", new { nombre, fabricante = "Microsoft", anioLanzamiento = 2020 });

        Catalogo.Recargar();
        Catalogo.AbrirPlataformas();

        var celdas = Catalogo.CeldasDeFila(nombre);
        Assert.Multiple(() =>
        {
            Assert.That(celdas[0], Is.EqualTo(id.ToString()));
            Assert.That(celdas[1], Is.EqualTo(nombre));
            Assert.That(celdas[2], Is.EqualTo("Microsoft"));
            Assert.That(celdas[3], Is.EqualTo("2020"));
        });
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Sin sesión la API de plataformas no entrega datos (401) y la página pide login")]
    public void Consultar_SinSesion_NoMuestraDatos()
    {
        Driver.Navigate().GoToUrl($"{Configuracion.UrlBase}/api/plataformas");
        Assert.That(Driver.PageSource, Does.Not.Contain("fabricante"));

        Driver.Navigate().GoToUrl($"{Configuracion.UrlBase}/index.html");
        Assert.That(Login.EstaEnLogin(), Is.True);
    }

    [Test, Category(TipoPrueba.Limites)]
    [Description("Plataforma con nombre de 60 caracteres y campos opcionales vacíos se muestra completa")]
    public void Consultar_NombreMaximoYCamposOpcionalesVacios_SeMuestraCompleto()
    {
        IniciarSesionValida();
        var nombre = NombreUnico("Larga").PadRight(60, 'Z');
        CrearPorApi("/api/plataformas", new { nombre, fabricante = (string?)null, anioLanzamiento = (int?)null });

        Catalogo.Recargar();
        Catalogo.AbrirPlataformas();

        var celdas = Catalogo.CeldasDeFila(nombre);
        Assert.Multiple(() =>
        {
            Assert.That(celdas[1], Has.Length.EqualTo(60));
            Assert.That(celdas[2], Is.Empty);
            Assert.That(celdas[3], Is.Empty);
        });
    }
}
