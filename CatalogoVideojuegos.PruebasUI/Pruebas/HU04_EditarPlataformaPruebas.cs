using CatalogoVideojuegos.PruebasUI.Soporte;

namespace CatalogoVideojuegos.PruebasUI.Pruebas;

/// <summary>
/// HU-04: Como administrador quiero editar los datos de una plataforma
/// para corregir errores o mantener la información actualizada.
/// </summary>
[TestFixture]
public class HU04_EditarPlataformaPruebas : PruebaBase
{
    protected override string HistoriaUsuario => Historia.HU04;

    private string _nombre = null!;

    [SetUp]
    public void Preparar()
    {
        IniciarSesionValida();
        _nombre = NombreUnico("Editar");
        CrearPorApi("/api/plataformas", new { nombre = _nombre, fabricante = "Original", anioLanzamiento = 2005 });
        Catalogo.Recargar();
        Catalogo.AbrirPlataformas();
    }

    [Test, Category(TipoPrueba.CaminoFeliz)]
    [Description("Edita fabricante y año; la tabla refleja los cambios")]
    public void Editar_DatosValidos_SeActualiza()
    {
        Catalogo.Editar(_nombre);
        Assert.That(Catalogo.ValorCampo("nombre"), Is.EqualTo(_nombre), "El formulario debe cargar los datos actuales");

        Catalogo.EscribirCampo("fabricante", "Actualizado");
        Catalogo.EscribirCampo("anioLanzamiento", "2012");
        var mensaje = Catalogo.Guardar();

        Assert.That(mensaje, Is.EqualTo("Registro actualizado correctamente."));
        Assert.That(Catalogo.TituloDelFormulario(), Is.EqualTo("Nuevo registro"));
        Catalogo.EsperarCelda(_nombre, 2, "Actualizado");
        var celdas = Catalogo.CeldasDeFila(_nombre);
        Assert.Multiple(() =>
        {
            Assert.That(celdas[2], Is.EqualTo("Actualizado"));
            Assert.That(celdas[3], Is.EqualTo("2012"));
        });
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Cambiar el nombre a uno que ya existe es rechazado y no se modifica el registro")]
    public void Editar_NombreDeOtraPlataforma_MuestraErrorYNoCambia()
    {
        var otra = NombreUnico("Existente");
        CrearPorApi("/api/plataformas", new { nombre = otra, fabricante = "X", anioLanzamiento = 2001 });
        Catalogo.Recargar();
        Catalogo.AbrirPlataformas();

        Catalogo.Editar(_nombre);
        Catalogo.EscribirCampo("nombre", otra);
        var mensaje = Catalogo.Guardar();

        Assert.That(mensaje, Is.EqualTo($"Ya existe una plataforma llamada \"{otra}\"."));
        Assert.That(Catalogo.ExisteFila(_nombre), Is.True, "La plataforma original debe conservar su nombre");
    }

    [Category(TipoPrueba.Limites)]
    [TestCase("2100", true, Category = TipoPrueba.Limites, Description = "Año 2100 (máximo) es aceptado al editar")]
    [TestCase("2101", false, Category = TipoPrueba.Limites, Description = "Año 2101 (máximo + 1) es rechazado al editar")]
    public void Editar_AnioEnElLimiteSuperior(string anio, bool debeAceptarse)
    {
        Catalogo.Editar(_nombre);
        Catalogo.EscribirCampo("anioLanzamiento", anio);
        var mensaje = Catalogo.Guardar();

        if (debeAceptarse)
        {
            Assert.That(mensaje, Is.EqualTo("Registro actualizado correctamente."));
            Catalogo.EsperarCelda(_nombre, 3, anio);
            Assert.That(Catalogo.CeldasDeFila(_nombre)[3], Is.EqualTo(anio));
        }
        else
        {
            Assert.That(mensaje, Is.EqualTo("El año de lanzamiento debe estar entre 1970 y 2100."));
            Assert.That(Catalogo.CeldasDeFila(_nombre)[3], Is.EqualTo("2005"), "El año no debe cambiar");
        }
    }
}
