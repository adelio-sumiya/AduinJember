using AduinJember.Models;

namespace AduinJember.Repositories;

// Kontrak akses data untuk tabel admins, termasuk pengecekan role admin.
public interface IAdminRepository
{
    Task<Admin?> GetByIdAsync(Guid id);
    Task<Admin?> GetByEmailAsync(string email);
    Task<bool> IsAdminAsync(Guid id);
    Task<Admin> CreateAsync(Admin admin);
    Task<Admin> UpdateAsync(Admin admin);
}
