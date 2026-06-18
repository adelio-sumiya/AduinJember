using AduinJember.Configuration;
using AduinJember.Models;
using Microsoft.EntityFrameworkCore;

namespace AduinJember.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    // Mencari user berdasarkan primary key.
    public async Task<User?> GetByIdAsync(Guid id) =>
        await db.Users.FindAsync(id);

    // Dipakai jika perlu mencari user berdasarkan email.
    public async Task<User?> GetByEmailAsync(string email) =>
        await db.Users.FirstOrDefaultAsync(u => u.Email == email);

    // Mengambil semua user dan mengurutkannya berdasarkan nama.
    public async Task<IEnumerable<User>> GetAllAsync() =>
        await db.Users.OrderBy(u => u.Nama).ToListAsync();

    public async Task<User> CreateAsync(User user)
    {
        // Add menandai entity baru, SaveChangesAsync mengeksekusi INSERT ke database.
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        // Update menandai entity sebagai berubah, lalu EF Core membuat query UPDATE.
        db.Users.Update(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task DeleteAsync(Guid id)
    {
        // Data dicari dulu agar bisa memberi pesan error jika user tidak ditemukan.
        var user = await db.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User tidak ditemukan.");
        db.Users.Remove(user);
        await db.SaveChangesAsync();
    }
}
