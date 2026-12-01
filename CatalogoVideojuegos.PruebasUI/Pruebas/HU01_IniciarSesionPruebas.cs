using CatalogoVideojuegos.PruebasUI.Soporte;

namespace CatalogoVideojuegos.PruebasUI.Pruebas;

/// <summary>
/// HU-01: Como administrador del catálogo quiero iniciar sesión con mi usuario y contraseña
/// para que solo personas autorizadas puedan gestionar la información.
/// </summary>
[TestFixture]
public class HU01_IniciarSesionPruebas : PruebaBase
{
    protected override string HistoriaUsuario => Historia.HU01;

    [Test, Category(TipoPrueba.CaminoFeliz)]
    [Description("Inicia sesión con credenciales válidas y entra al catálogo")]
    public void IniciarSesion_CredencialesValidas_MuestraElCatalogo()
    {
        Login.Abrir();
        Login.Ingresar(Configuracion.Usuario, Configuracion.Contrasena);

        Catalogo.EsperarQueCargue();
        Assert.That(Catalogo.NombreUsuarioMostrado(), Is.EqualTo(Configuracion.Usuario));
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Con contraseña incorrecta se muestra error y no se entra")]
    public void IniciarSesion_ContrasenaIncorrecta_MuestraError()
    {
        Login.Abrir();
        Login.Ingresar(Configuracion.Usuario, "ClaveMala99");

        Assert.That(Login.ObtenerMensaje(), Is.EqualTo("Usuario o contraseña incorrectos."));
        Assert.That(Login.EstaEnLogin(), Is.True);
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Con los campos vacíos se pide completar usuario y contraseña")]
    public void IniciarSesion_CamposVacios_MuestraError()
    {
        Login.Abrir();
        Login.Ingresar("", "");

        Assert.That(Login.ObtenerMensaje(), Is.EqualTo("Debe ingresar el usuario y la contraseña."));
        Assert.That(Login.EstaEnLogin(), Is.True);
    }

    [Test, Category(TipoPrueba.Negativa)]
    [Description("Entrar al catálogo sin haber iniciado sesión redirige al login")]
    public void AbrirCatalogo_SinSesion_RedirigeAlLogin()
    {
        Driver.Navigate().GoToUrl($"{Configuracion.UrlBase}/index.html");

        Assert.That(Login.EstaEnLogin(), Is.True);
    }

    [Category(TipoPrueba.Limites)]
    [TestCase("12345", Category = TipoPrueba.Limites, Description = "Contraseña de 5 caracteres (mínimo - 1) es rechazada")]
    [TestCase("123456789012345678901", Category = TipoPrueba.Limites, Description = "Contraseña de 21 caracteres (máximo + 1) es rechazada")]
    public void IniciarSesion_ContrasenaFueraDeLimites_MuestraError(string contrasena)
    {
        Login.Abrir();
        Login.Ingresar(Configuracion.Usuario, contrasena);

        Assert.That(Login.ObtenerMensaje(), Is.EqualTo("La contraseña debe tener entre 6 y 20 caracteres."));
        Assert.That(Login.EstaEnLogin(), Is.True);
    }

    [Test, Category(TipoPrueba.Limites)]
    [Description("Usuario de 31 caracteres (máximo + 1) es rechazado")]
    public void IniciarSesion_UsuarioDe31Caracteres_MuestraError()
    {
        Login.Abrir();
        Login.Ingresar(new string('a', 31), Configuracion.Contrasena);

        Assert.That(Login.ObtenerMensaje(), Is.EqualTo("El usuario no puede superar los 30 caracteres."));
    }
}
