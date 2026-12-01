using CatalogoVideojuegos.PruebasUI.Soporte;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CatalogoVideojuegos.PruebasUI.Paginas;

/// <summary>
/// Page Object de la página de inicio de sesión (login.html).
/// Agrupa los localizadores y acciones para que las pruebas sean fáciles de leer.
/// </summary>
public class LoginPagina
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _espera;

    private static readonly By CampoUsuario = By.Id("usuario");
    private static readonly By CampoContrasena = By.Id("contrasena");
    private static readonly By BotonIngresar = By.Id("btn-ingresar");
    private static readonly By Mensaje = By.Id("mensaje-login");

    public LoginPagina(IWebDriver driver)
    {
        _driver = driver;
        _espera = new WebDriverWait(driver, Configuracion.Espera);
    }

    public void Abrir()
    {
        _driver.Navigate().GoToUrl($"{Configuracion.UrlBase}/login.html");
        _espera.Until(d => d.FindElement(BotonIngresar).Displayed);
        Pausa();
    }

    public void Ingresar(string usuario, string contrasena)
    {
        Escribir(CampoUsuario, usuario);
        Escribir(CampoContrasena, contrasena);
        _driver.FindElement(BotonIngresar).Click();
        Pausa();
    }

    /// <summary>Espera a que aparezca un mensaje (error o éxito) y devuelve su texto.</summary>
    public string ObtenerMensaje() =>
        _espera.Until(d =>
        {
            var texto = d.FindElement(Mensaje).Text;
            return string.IsNullOrWhiteSpace(texto) ? null : texto;
        })!;

    public bool EstaEnLogin()
    {
        _espera.Until(d => d.Url.Contains("login.html") && d.FindElements(BotonIngresar).Count > 0);
        return true;
    }

    private void Escribir(By localizador, string texto)
    {
        var campo = _driver.FindElement(localizador);
        campo.Clear();
        campo.SendKeys(texto);
    }

    private static void Pausa()
    {
        if (Configuracion.PausaMs > 0) Thread.Sleep(Configuracion.PausaMs);
    }
}
