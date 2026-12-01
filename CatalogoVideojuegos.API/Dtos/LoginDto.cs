using System.ComponentModel.DataAnnotations;

namespace CatalogoVideojuegos.API.Dtos;

/// <summary>
/// Credenciales que se reciben en el inicio de sesión.
/// </summary>
public class LoginDto
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(30, ErrorMessage = "El usuario no puede superar los 30 caracteres.")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 20 caracteres.")]
    public string Contrasena { get; set; } = string.Empty;
}
