using AduinJember.Configuration;
using AduinJember.Models;
using Microsoft.EntityFrameworkCore;

namespace AduinJember.Repositories;

public class RiwayatRepository(AppDbContext db) : IRiwayatRepository
{
    public async Task<IEnumerable<RiwayatSambat>> GetAllAsync(string? kategori = null)
    {
        // Riwayat di-join dengan Sambat dan Admin agar response bisa menampilkan
        // judul laporan, kategori, dan nama admin yang mengubah status.
        var query = db.RiwayatSambats
            .Include(r => r.Sambat)
            .Include(r => r.Admin)
            .AsQueryable();

        // Filter kategori berasal dari data laporan Sambat yang terhubung.
        if (!string.IsNullOrEmpty(kategori))
            query = query.Where(r => r.Sambat!.Kategori == kategori);

        return await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    // Mengambil semua perubahan status untuk satu laporan tertentu.
    public async Task<IEnumerable<RiwayatSambat>> GetBySambatIdAsync(Guid idSambat) =>
        await db.RiwayatSambats
            .Include(r => r.Admin)
            .Where(r => r.IdSambat == idSambat)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<RiwayatSambat> CreateAsync(RiwayatSambat riwayat)
    {
        // Riwayat dibuat setiap kali admin mengubah status laporan Sambat.
        db.RiwayatSambats.Add(riwayat);
        await db.SaveChangesAsync();
        return riwayat;
    }
}
