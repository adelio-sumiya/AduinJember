namespace AduinJember.Configuration;

// Model konfigurasi Supabase yang dibaca dari appsettings.json.
public class SupabaseSettings
{
    public string Url { get; set; } = string.Empty;
    public string AnonKey { get; set; } = string.Empty;
    public string ServiceRoleKey { get; set; } = string.Empty;
    public string JwtSecret { get; set; } = string.Empty;
}
