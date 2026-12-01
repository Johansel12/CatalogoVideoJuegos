using CatalogoVideojuegos.PruebasUI.Soporte;

namespace CatalogoVideojuegos.PruebasUI.Pruebas;

/// <summary>
/// HU-05: Como administrador quiero eliminar una plataforma que ya no se usa,
/// con una confirmación previa y sin dejar videojuegos huérfanos.
/// </summary>
[TestFixture]
public class HU05_EliminarPlataformaPruebas : PruebaBase
{
    protected override string HistoriaUsuario => Historia.HU05;

    private string _nombre = null!;
    private int _id;

    [SetUp]
    public void Preparar()
    {
        IniciarSesionValida();
        _nombre = NombreUnico("Eliminar");
        _id = CrearPorApi("/api/plataformas", new { nombre = _nombre, fabricante = "Temporal", anioLanzamiento = 2015 });
        Catalogo.Recargar();
        Catalogo.AbrirPlataformas();
    }

    [Test, Category(TipoPrueba.CaminoFeliz)]
    [Description("Elimina una plataforma confirmando el mensaje y desaparece de la tabla")]
    public void Eliminar_Confirmando_SeQuitaDeLaTabla()
    {
        var mensaje = Catalogo.Eliminar(_nombre, confirmar: true);

        Assert.That(mensaje, Is.EqualTo("Registro eliminado correctamente."));
        Catalogo.EsperarFila(_nombre, debeExistir: false);
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Si se cancela la confirmación, la plataforma no se elimina")]
    public void Eliminar_CancelandoLaConfirmacion_NoSeElimina()
    {
        Catalogo.Eliminar(_nombre, confirmar: false);

        Catalogo.Recargar();
        Catalogo.AbrirPlataformas();
        Assert.That(Catalogo.ExisteFila(_nombre), Is.True);
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("No se puede eliminar una plataforma que tiene videojuegos asociados")]
    public void Eliminar_ConVideojuegosAsociados_MuestraError()
    {
        CrearVideojuegoEnLaPlataforma();

        var mensaje = Catalogo.Eliminar(_nombre, confirmar: true);

        Assert.That(mensaje, Is.EqualTo("No se puede eliminar la plataforma porque tiene videojuegos asociados."));
        Assert.That(Catalogo.ExisteFila(_nombre), Is.True);
    }

    [Test, Category(TipoPrueba.Limites)]
    [Description("Con 1 videojuego asociado se bloquea; al quedar en 0 asociados sí se elimina")]
    public void Eliminar_DeUnoACeroVideojuegosAsociados()
    {
        var idVideojuego = CrearVideojuegoEnLaPlataforma();

        var bloqueado = Catalogo.Eliminar(_nombre, confirmar: true);
        Assert.That(bloqueado, Does.StartWith("No se puede eliminar"));

        EliminarPorApi("/api/videojuegos", idVideojuego);

        var eliminado = Catalogo.Eliminar(_nombre, confirmar: true);
        Assert.That(eliminado, Is.EqualTo("Registro eliminado correctamente."));
        Catalogo.EsperarFila(_nombre, debeExistir: false);
    }

    private int CrearVideojuegoEnLaPlataforma()
    {
        var idDesarrolladora = CrearPorApi("/api/desarrolladoras",
            new { nombre = NombreUnico("Estudio"), pais = "República Dominicana", anioFundacion = 2010 });

        return CrearPorApi("/api/videojuegos", new
        {
            titulo = NombreUnico("Juego"),
            genero = "Acción",
            precio = 19.99,
            fechaLanzamiento = "2024-05-10",
            desarrolladoraId = idDesarrolladora,
            plataformaId = _id
        });
    }
}
