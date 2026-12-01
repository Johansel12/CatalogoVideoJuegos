using CatalogoVideojuegos.PruebasUI.Soporte;

namespace CatalogoVideojuegos.PruebasUI.Pruebas;

/// <summary>
/// HU-02: Como administrador quiero registrar una plataforma (nombre, fabricante y año)
/// para poder asociarla luego a los videojuegos del catálogo.
/// </summary>
[TestFixture]
public class HU02_RegistrarPlataformaPruebas : PruebaBase
{
    protected override string HistoriaUsuario => Historia.HU02;

    [SetUp]
    public void Preparar()
    {
        IniciarSesionValida();
        Catalogo.AbrirPlataformas();
    }

    [Test, Category(TipoPrueba.CaminoFeliz)]
    [Description("Registra una plataforma con datos válidos y aparece en la tabla")]
    public void Registrar_DatosValidos_SeGuardaYApareceEnLaTabla()
    {
        var nombre = NombreUnico("Consola");

        Catalogo.LlenarPlataforma(nombre, "Nintendo", "2017");
        var mensaje = Catalogo.Guardar();

        Assert.That(mensaje, Is.EqualTo("Registro creado correctamente."));
        Assert.That(Catalogo.ClaseDelMensaje(), Does.Contain("exito"));
        Catalogo.EsperarFila(nombre);
        var celdas = Catalogo.CeldasDeFila(nombre);
        Assert.Multiple(() =>
        {
            Assert.That(celdas[2], Is.EqualTo("Nintendo"));
            Assert.That(celdas[3], Is.EqualTo("2017"));
        });
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Sin nombre no se guarda y se muestra 'El nombre es obligatorio.'")]
    public void Registrar_SinNombre_MuestraError()
    {
        Catalogo.LlenarPlataforma("", "Sony", "2020");
        var mensaje = Catalogo.Guardar();

        Assert.That(mensaje, Is.EqualTo("El nombre es obligatorio."));
        Assert.That(Catalogo.ClaseDelMensaje(), Does.Contain("error"));
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Un nombre que ya existe es rechazado (no se permiten duplicados)")]
    public void Registrar_NombreDuplicado_MuestraError()
    {
        var nombre = NombreUnico("Duplicada");
        Catalogo.LlenarPlataforma(nombre, "Sega", "1998");
        Catalogo.Guardar();
        Catalogo.EsperarFila(nombre);

        Catalogo.LlenarPlataforma(nombre, "Otra", "2000");
        var mensaje = Catalogo.Guardar();

        Assert.That(mensaje, Is.EqualTo($"Ya existe una plataforma llamada \"{nombre}\"."));
    }

    [Category(TipoPrueba.Limites)]
    [TestCase(60, true, Category = TipoPrueba.Limites, Description = "Nombre de 60 caracteres (máximo) es aceptado")]
    [TestCase(61, false, Category = TipoPrueba.Limites, Description = "Nombre de 61 caracteres (máximo + 1) es rechazado")]
    public void Registrar_LongitudDelNombre(int longitud, bool debeAceptarse)
    {
        var nombre = NombreUnico("Limite").PadRight(longitud, 'X');

        Catalogo.LlenarPlataforma(nombre, "Fabricante", "2010");
        var mensaje = Catalogo.Guardar();

        if (debeAceptarse)
        {
            Assert.That(mensaje, Is.EqualTo("Registro creado correctamente."));
            Catalogo.EsperarFila(nombre);
        }
        else
        {
            Assert.That(mensaje, Is.EqualTo("El nombre no puede superar los 60 caracteres."));
            Assert.That(Catalogo.ExisteFila(nombre), Is.False);
        }
    }

    [Category(TipoPrueba.Limites)]
    [TestCase("1970", true, Category = TipoPrueba.Limites, Description = "Año 1970 (mínimo) es aceptado")]
    [TestCase("1969", false, Category = TipoPrueba.Limites, Description = "Año 1969 (mínimo - 1) es rechazado")]
    public void Registrar_AnioDeLanzamiento(string anio, bool debeAceptarse)
    {
        var nombre = NombreUnico("Anio");

        Catalogo.LlenarPlataforma(nombre, "Atari", anio);
        var mensaje = Catalogo.Guardar();

        if (debeAceptarse)
        {
            Assert.That(mensaje, Is.EqualTo("Registro creado correctamente."));
            Catalogo.EsperarFila(nombre);
        }
        else
        {
            Assert.That(mensaje, Is.EqualTo("El año de lanzamiento debe estar entre 1970 y 2100."));
            Assert.That(Catalogo.ExisteFila(nombre), Is.False);
        }
    }
}
