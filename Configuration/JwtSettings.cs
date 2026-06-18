namespace AduinJember.Configuration;

// Model konfigurasi JWT jika aplikasi membutuhkan pengaturan token lokal.
public class JwtSettings
{
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
}
