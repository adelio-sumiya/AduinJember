using AduinJember.DTOs;

namespace AduinJember.Services;

// Interface mendefinisikan kontrak AuthService. Program.cs memakai interface ini
// agar controller tidak bergantung langsung pada class implementasi.
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
