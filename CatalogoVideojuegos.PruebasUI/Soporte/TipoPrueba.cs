namespace CatalogoVideojuegos.PruebasUI.Soporte;

/// <summary>
/// Tipos de prueba exigidos para cada flujo. Se usan como [Category] de NUnit,
/// así se pueden filtrar: dotnet test --filter "TestCategory=Prueba negativa"
/// </summary>
public static class TipoPrueba
{
    public const string CaminoFeliz = "Camino feliz";
    public const string Negativa = "Prueba negativa";
    public const string Limites = "Prueba de límites";
}

/// <summary>
/// Nombres de las historias de usuario (tal como están en el tablero de Jira / Azure DevOps).
/// </summary>
public static class Historia
{
    public const string HU01 = "HU-01 Iniciar sesión";
    public const string HU02 = "HU-02 Registrar plataforma";
    public const string HU03 = "HU-03 Consultar plataformas";
    public const string HU04 = "HU-04 Editar plataforma";
    public const string HU05 = "HU-05 Eliminar plataforma";
}
