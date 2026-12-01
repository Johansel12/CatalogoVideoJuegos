using System.Security.Claims;
using CatalogoVideojuegos.API.Dtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoVideojuegos.API.Controllers;

/// <summary>
/// Inicio y cierre de sesión con cookie.
/// Las credenciales válidas se configuran en appsettings.json (sección "Autenticacion").
/// </summary>
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuracion;

    public AuthController(IConfiguration configuracion)
    {
        _configuracion = configuracion;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var usuarioValido = _configuracion["Autenticacion:Usuario"];
        var contrasenaValida = _configuracion["Autenticacion:Contrasena"];

        var correcto =
            string.Equals(dto.Usuario.Trim(), usuarioValido, StringComparison.OrdinalIgnoreCase) &&
            dto.Contrasena == contrasenaValida;

        if (!correcto)
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });

        var identidad = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, usuarioValido!) },
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidad));

        return Ok(new { usuario = usuarioValido });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpGet("sesion")]
    public IActionResult Sesion() =>
        User.Identity?.IsAuthenticated == true
            ? Ok(new { usuario = User.Identity.Name })
            : Unauthorized(new { mensaje = "No hay una sesión activa." });
}
