using CatalogoVideojuegos.PruebasUI.Soporte;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CatalogoVideojuegos.PruebasUI.Paginas;

/// <summary>
/// Page Object de la página principal (index.html) con el CRUD genérico.
/// Las pruebas usan el módulo "Plataformas".
/// </summary>
public class CatalogoPagina
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _espera;

    private static readonly By UsuarioActual = By.Id("usuario-actual");
    private static readonly By BotonCerrarSesion = By.Id("cerrar-sesion");
    private static readonly By Formulario = By.Id("formulario");
    private static readonly By TituloFormulario = By.Id("titulo-formulario");
    private static readonly By Mensaje = By.Id("mensaje");
    private static readonly By FilasTabla = By.CssSelector("#tabla-cuerpo tr");
    private static readonly By BotonGuardar = By.CssSelector("#formulario button[type=submit]");

    public CatalogoPagina(IWebDriver driver)
    {
        _driver = driver;
        _espera = new WebDriverWait(driver, Configuracion.Espera);
        _espera.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    public void EsperarQueCargue()
    {
        _espera.Until(d => d.Url.Contains("index.html") || d.Url.TrimEnd('/') == Configuracion.UrlBase);
        _espera.Until(d => !string.IsNullOrWhiteSpace(d.FindElement(UsuarioActual).Text));
        Pausa();
    }

    public string NombreUsuarioMostrado() => _driver.FindElement(UsuarioActual).Text;

    public void AbrirModulo(string identificador, string titulo)
    {
        _espera.Until(d => d.FindElement(By.Id($"menu-{identificador}"))).Click();
        // El encabezado de la tabla cambia al título del módulo y luego se cargan las filas
        _espera.Until(d => d.FindElements(By.CssSelector("section.tarjeta h2")).Any(h => h.Text == titulo));
        _espera.Until(d => d.FindElements(FilasTabla).Count > 0);
        Pausa();
    }

    public void AbrirPlataformas() => AbrirModulo("plataformas", "Plataformas");

    public void EscribirCampo(string nombreCampo, string valor)
    {
        var campo = _driver.FindElement(By.Id($"campo-{nombreCampo}"));
        campo.Clear();
        if (!string.IsNullOrEmpty(valor)) campo.SendKeys(valor);
    }

    public void LlenarPlataforma(string nombre, string fabricante, string anio)
    {
        EscribirCampo("nombre", nombre);
        EscribirCampo("fabricante", fabricante);
        EscribirCampo("anioLanzamiento", anio);
        Pausa();
    }

    /// <summary>Presiona Guardar y devuelve el mensaje que muestra la página.</summary>
    public string Guardar()
    {
        LimpiarMensaje();
        _driver.FindElement(BotonGuardar).Click();
        var mensaje = EsperarMensaje();
        Pausa();
        return mensaje;
    }

    public string ClaseDelMensaje() => _driver.FindElement(Mensaje).GetDomAttribute("class") ?? "";

    /// <summary>Busca la fila de la tabla cuya columna Nombre coincide exactamente.</summary>
    public IWebElement? BuscarFila(string nombre)
    {
        foreach (var fila in _driver.FindElements(FilasTabla))
        {
            var celdas = fila.FindElements(By.TagName("td"));
            if (celdas.Count > 1 && celdas[1].Text == nombre) return fila;
        }
        return null;
    }

    public bool ExisteFila(string nombre) => BuscarFila(nombre) is not null;

    /// <summary>Espera hasta que la fila aparezca (o desaparezca) en la tabla.</summary>
    public void EsperarFila(string nombre, bool debeExistir = true) =>
        _espera.Until(_ => ExisteFila(nombre) == debeExistir);

    /// <summary>
    /// Espera a que la tabla se recargue y la celda indicada muestre el valor esperado.
    /// (La tabla se vuelve a cargar justo después de mostrar el mensaje de éxito.)
    /// </summary>
    public void EsperarCelda(string nombre, int columna, string valorEsperado) =>
        _espera.Until(_ =>
        {
            var fila = BuscarFila(nombre);
            return fila is not null && fila.FindElements(By.TagName("td"))[columna].Text == valorEsperado;
        });

    public IReadOnlyList<string> CeldasDeFila(string nombre)
    {
        var fila = BuscarFila(nombre) ?? throw new AssertionException($"No se encontró la fila '{nombre}'.");
        return fila.FindElements(By.TagName("td")).Select(c => c.Text).ToList();
    }

    public void Editar(string nombre)
    {
        var fila = BuscarFila(nombre) ?? throw new AssertionException($"No se encontró la fila '{nombre}'.");
        fila.FindElement(By.CssSelector("[data-editar]")).Click();
        _espera.Until(d => d.FindElement(TituloFormulario).Text.StartsWith("Editando"));
        Pausa();
    }

    public string TituloDelFormulario() => _driver.FindElement(TituloFormulario).Text;

    public string ValorCampo(string nombreCampo) =>
        _driver.FindElement(By.Id($"campo-{nombreCampo}")).GetDomProperty("value") ?? "";

    /// <summary>
    /// Presiona Eliminar y responde el cuadro de confirmación del navegador.
    /// Devuelve el mensaje mostrado (vacío si se canceló).
    /// </summary>
    public string Eliminar(string nombre, bool confirmar)
    {
        var fila = BuscarFila(nombre) ?? throw new AssertionException($"No se encontró la fila '{nombre}'.");
        LimpiarMensaje();
        fila.FindElement(By.CssSelector("[data-eliminar]")).Click();

        var alerta = _espera.Until(d =>
        {
            try { return d.SwitchTo().Alert(); }
            catch (NoAlertPresentException) { return null; }
        })!;
        Pausa();

        if (!confirmar)
        {
            alerta.Dismiss();
            return string.Empty;
        }

        alerta.Accept();
        var mensaje = EsperarMensaje();
        Pausa();
        return mensaje;
    }

    public void CerrarSesion()
    {
        _driver.FindElement(BotonCerrarSesion).Click();
        Pausa();
    }

    public void Recargar()
    {
        _driver.Navigate().Refresh();
        EsperarQueCargue();
    }

    private string EsperarMensaje() =>
        _espera.Until(d =>
        {
            var texto = d.FindElement(Mensaje).Text;
            return string.IsNullOrWhiteSpace(texto) ? null : texto;
        })!;

    /// <summary>
    /// Borra el mensaje anterior para que la espera detecte el nuevo,
    /// aunque el texto sea igual al de una acción previa.
    /// </summary>
    private void LimpiarMensaje() =>
        ((IJavaScriptExecutor)_driver).ExecuteScript("document.getElementById('mensaje').textContent = '';");

    private static void Pausa()
    {
        if (Configuracion.PausaMs > 0) Thread.Sleep(Configuracion.PausaMs);
    }
}
