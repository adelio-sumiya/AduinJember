using AduinJember.Models;

namespace AduinJember.Repositories;

// Kontrak akses data untuk tabel riwayat_sambat.
public interface IRiwayatRepository
{
    Task<IEnumerable<RiwayatSambat>> GetAllAsync(string? kategori = null);
    Task<IEnumerable<RiwayatSambat>> GetBySambatIdAsync(Guid idSambat);
    Task<RiwayatSambat> CreateAsync(RiwayatSambat riwayat);
}
