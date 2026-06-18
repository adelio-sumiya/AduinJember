using AduinJember.DTOs;
using AduinJember.Services;
using Microsoft.AspNetCore.Mvc;

namespace AduinJember.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    // Controller auth hanya menerima request HTTP lalu menyerahkan proses utama
    // ke AuthService. Ini membuat controller tetap tipis dan mudah dibaca.

    /// <summary>Registrasi akun user baru</summary>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register([FromBody] RegisterRequest request)
    {
        // AuthService akan mendaftarkan akun ke Supabase Auth sekaligus
        // menyimpan profil user ke tabel users.
        var result = await authService.RegisterAsync(request);
        return Ok(new ApiResponse<AuthResponse>(true, "Registrasi berhasil.", result));
    }

    /// <summary>Login user atau admin</summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] LoginRequest request)
    {
        // Response login berisi access token, role, dan data profil.
        var result = await authService.LoginAsync(request);
        return Ok(new ApiResponse<AuthResponse>(true, "Login berhasil.", result));
    }
}
