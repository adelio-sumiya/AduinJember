namespace AduinJember.DTOs;

// DTO (Data Transfer Object) adalah bentuk data yang dikirim/diterima API.
// Dengan DTO, struktur response API tidak harus sama persis dengan struktur tabel database.

// Data untuk proses autentikasi: register, login, dan response token.
public record RegisterRequest(string Email, string Password, string Nama, string? Nik);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string AccessToken, string TokenType, int ExpiresIn, string Role, UserProfileDto Profile);

// Data profil user biasa yang aman dikirim ke frontend.
public record UserProfileDto(Guid IdUser, string Nama, string Email, string? Nik, string? FotoProfil, DateTime CreatedAt);
public record UpdateUserRequest(string? Nama, string? Nik, string? FotoProfil);

// Data profil admin. Field instansi dan jabatan hanya relevan untuk admin.
public record AdminProfileDto(Guid IdAdmin, string Nama, string Email, string? Instansi, string? Jabatan, string? FotoProfil);

// Request untuk membuat laporan Sambat. Latitude/Longitude boleh kosong
// karena tidak semua laporan harus memiliki titik lokasi.
public record CreateSambatRequest(
    string Judul,
    string Deskripsi,
    string? FotoUrl,
    double? Latitude,
    double? Longitude,
    string? AlamatLengkap,
    string? Kategori        // Sosial | Infrastruktur | Layanan Umum
);

// Request admin saat mengubah status laporan. Catatan bersifat opsional.
public record UpdateSambatStatusRequest(
    string Status,          // menunggu | diproses | ditindaklanjuti | selesai | ditolak
    string? Catatan
);

// Response laporan Sambat yang sudah digabung dengan info user pelapor.
public record SambatDto(
    Guid IdSambat,
    Guid? IdUser,
    Guid? IdAdmin,
    string Judul,
    string Deskripsi,
    string? FotoUrl,
    double? Latitude,
    double? Longitude,
    string? AlamatLengkap,
    string Status,
    string? Kategori,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string? NamaUser,
    string? EmailUser
);

// Response riwayat perubahan status Sambat. Ini penting untuk audit:
// siapa admin yang mengubah, dari status apa, ke status apa, dan kapan.
public record RiwayatSambatDto(
    Guid IdRiwayat,
    Guid IdSambat,
    Guid? IdAdmin,
    string StatusLama,
    string StatusBaru,
    string? Catatan,
    DateTime CreatedAt,
    string? NamaAdmin,
    string? JudulSambat,
    string? KategoriSambat
);

// Request untuk fitur Gawat, yaitu laporan darurat yang wajib menyertakan GPS.
public record CreateGawatRequest(
    string JenisDarurat,    // Kecelakaan | Kriminal | Bencana
    double Latitude,
    double Longitude
);

public record UpdateGawatStatusRequest(
    string Status           // Mencari Bantuan | Ditangani | Selesai
);

// Response laporan darurat yang ditampilkan ke user/admin.
public record GawatDto(
    Guid IdGawat,
    Guid? IdUser,
    Guid? IdAdmin,
    string JenisDarurat,
    double Latitude,
    double Longitude,
    string Status,
    DateTime CreatedAt,
    string? NamaUser,
    string? EmailUser
);

// Woro-Woro adalah informasi/pengumuman dari admin untuk user.
public record CreateWoroWoroRequest(
    string Judul,
    string Konten,
    string? Kategori,        // Infrastruktur | Kebersihan | Keamanan | Kesehatan | Lainnya
    string? FotoUrl
);

public record UpdateWoroWoroRequest(
    string? Judul,
    string? Konten,
    string? Kategori,
    string? FotoUrl
);

public record WoroWoroDto(
    Guid IdWoro,
    Guid? IdAdmin,
    string Judul,
    string Konten,
    string? Kategori,
    string? FotoUrl,
    DateTime CreatedAt,
    string? NamaAdmin
);

// Bentuk response standar agar semua endpoint API konsisten.
public record ApiResponse<T>(bool Success, string Message, T? Data);
public record PaginatedResponse<T>(bool Success, string Message, IEnumerable<T> Data, int Total, int Page, int PageSize);
