using System.Net;
using System.Text;

namespace CatalogoVideojuegos.PruebasUI.Soporte;

/// <summary>
/// Resultado de un caso de prueba, usado para construir el reporte.
/// </summary>
public record ResultadoPrueba(
    string HistoriaUsuario,
    string TipoPrueba,
    string Nombre,
    string Descripcion,
    bool Exitosa,
    string? Mensaje,
    TimeSpan Duracion,
    string? Captura);

/// <summary>
/// Genera un reporte HTML con el resultado de cada prueba y su captura de pantalla.
/// El reporte queda en la carpeta Reportes/ en la raíz del repositorio.
/// </summary>
public static class ReporteHtml
{
    private static readonly List<ResultadoPrueba> Resultados = new();
    private static readonly object Bloqueo = new();
    private static DateTime _inicio = DateTime.Now;

    public static string CarpetaReportes { get; } = Path.Combine(BuscarRaizRepositorio(), "Reportes");
    public static string CarpetaCapturas { get; } = Path.Combine(CarpetaReportes, "capturas");

    public static void Iniciar()
    {
        _inicio = DateTime.Now;
        Directory.CreateDirectory(CarpetaCapturas);
        foreach (var archivo in Directory.GetFiles(CarpetaCapturas, "*.png"))
            File.Delete(archivo);
    }

    public static void Agregar(ResultadoPrueba resultado)
    {
        lock (Bloqueo) Resultados.Add(resultado);
    }

    public static string Generar()
    {
        List<ResultadoPrueba> resultados;
        lock (Bloqueo) resultados = Resultados.OrderBy(r => r.HistoriaUsuario).ThenBy(r => r.Nombre).ToList();

        var total = resultados.Count;
        var exitosas = resultados.Count(r => r.Exitosa);
        var fallidas = total - exitosas;
        var porcentaje = total == 0 ? 0 : exitosas * 100.0 / total;

        var html = new StringBuilder();
        html.Append($$"""
        <!DOCTYPE html>
        <html lang="es">
        <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>Reporte de pruebas automatizadas · Catálogo de Videojuegos</title>
        <style>
          body { font-family: "Segoe UI", system-ui, sans-serif; margin: 0; background: #f4f5fb; color: #1f2937; }
          header { background: linear-gradient(135deg, #4f46e5, #3730a3); color: #fff; padding: 1.5rem 2rem; }
          header h1 { margin: 0 0 .3rem; font-size: 1.5rem; }
          header p { margin: .15rem 0; opacity: .9; }
          main { padding: 1.5rem 2rem; max-width: 1200px; margin: auto; }
          .resumen { display: grid; grid-template-columns: repeat(4, 1fr); gap: 1rem; margin-bottom: 1.5rem; }
          .dato { background: #fff; border: 1px solid #e5e7eb; border-radius: 12px; padding: 1rem; }
          .dato span { display: block; color: #6b7280; font-size: .85rem; }
          .dato strong { font-size: 1.8rem; }
          .ok { color: #15803d; } .falla { color: #b91c1c; }
          h2 { margin: 2rem 0 .75rem; font-size: 1.15rem; }
          table { width: 100%; border-collapse: collapse; background: #fff; border: 1px solid #e5e7eb; border-radius: 12px; overflow: hidden; }
          th, td { text-align: left; padding: .6rem .7rem; border-bottom: 1px solid #e5e7eb; vertical-align: top; font-size: .9rem; }
          th { background: #eef2ff; color: #3730a3; }
          .etiqueta { display: inline-block; padding: .15rem .55rem; border-radius: 999px; font-size: .78rem; font-weight: 600; }
          .feliz { background: #dcfce7; color: #166534; }
          .negativa { background: #fee2e2; color: #991b1b; }
          .limites { background: #fef3c7; color: #92400e; }
          .estado-ok { background: #15803d; color: #fff; } .estado-falla { background: #b91c1c; color: #fff; }
          img.miniatura { width: 220px; border: 1px solid #e5e7eb; border-radius: 6px; }
          .detalle { color: #6b7280; font-size: .82rem; white-space: pre-line; }
          footer { text-align: center; color: #6b7280; font-size: .85rem; padding: 1.5rem; }
        </style>
        </head>
        <body>
        <header>
          <h1>Reporte de pruebas automatizadas con Selenium</h1>
          <p>Proyecto: Catálogo de Videojuegos (ASP.NET Core 8) · Pruebas: C# + NUnit + Selenium WebDriver</p>
          <p>Autor: Johansel Beltre de León · Matrícula 2025-1877 · Programación III (ITLA)</p>
          <p>Ejecución: {{_inicio:dd/MM/yyyy hh:mm tt}} · URL probada: {{WebUtility.HtmlEncode(Configuracion.UrlBase)}}</p>
        </header>
        <main>
          <section class="resumen">
            <div class="dato"><span>Pruebas ejecutadas</span><strong>{{total}}</strong></div>
            <div class="dato"><span>Exitosas</span><strong class="ok">{{exitosas}}</strong></div>
            <div class="dato"><span>Fallidas</span><strong class="falla">{{fallidas}}</strong></div>
            <div class="dato"><span>Porcentaje de éxito</span><strong>{{porcentaje:0.#}}%</strong></div>
          </section>
        """);

        foreach (var grupo in resultados.GroupBy(r => r.HistoriaUsuario))
        {
            html.Append($"""
              <h2>{WebUtility.HtmlEncode(grupo.Key)}</h2>
              <table>
                <thead><tr><th>Escenario</th><th>Tipo</th><th>Estado</th><th>Duración</th><th>Captura</th></tr></thead>
                <tbody>
            """);

            foreach (var r in grupo)
            {
                var claseTipo = r.TipoPrueba switch
                {
                    TipoPrueba.CaminoFeliz => "feliz",
                    TipoPrueba.Negativa => "negativa",
                    _ => "limites"
                };
                var estado = r.Exitosa
                    ? "<span class=\"etiqueta estado-ok\">Exitosa</span>"
                    : "<span class=\"etiqueta estado-falla\">Fallida</span>";
                var detalle = string.IsNullOrWhiteSpace(r.Mensaje)
                    ? ""
                    : $"<div class=\"detalle\">{WebUtility.HtmlEncode(r.Mensaje)}</div>";
                var captura = r.Captura is null
                    ? "—"
                    : $"<a href=\"capturas/{r.Captura}\" target=\"_blank\"><img class=\"miniatura\" src=\"capturas/{r.Captura}\" alt=\"Captura de {WebUtility.HtmlEncode(r.Nombre)}\"></a>";

                html.Append($"""
                    <tr>
                      <td><strong>{WebUtility.HtmlEncode(r.Descripcion)}</strong><div class="detalle">{WebUtility.HtmlEncode(r.Nombre)}</div>{detalle}</td>
                      <td><span class="etiqueta {claseTipo}">{WebUtility.HtmlEncode(r.TipoPrueba)}</span></td>
                      <td>{estado}</td>
                      <td>{r.Duracion.TotalSeconds:0.00} s</td>
                      <td>{captura}</td>
                    </tr>
                """);
            }

            html.Append("</tbody></table>");
        }

        html.Append("""
        </main>
        <footer>Reporte generado automáticamente por el proyecto CatalogoVideojuegos.PruebasUI</footer>
        </body>
        </html>
        """);

        Directory.CreateDirectory(CarpetaReportes);
        var ruta = Path.Combine(CarpetaReportes, "reporte-pruebas.html");
        File.WriteAllText(ruta, html.ToString(), Encoding.UTF8);
        return ruta;
    }

    /// <summary>
    /// Sube desde la carpeta de ejecución (bin/...) hasta encontrar el archivo .sln.
    /// </summary>
    private static string BuscarRaizRepositorio()
    {
        var carpeta = new DirectoryInfo(AppContext.BaseDirectory);
        while (carpeta is not null)
        {
            if (carpeta.GetFiles("*.sln").Length > 0) return carpeta.FullName;
            carpeta = carpeta.Parent;
        }
        return Directory.GetCurrentDirectory();
    }
}
