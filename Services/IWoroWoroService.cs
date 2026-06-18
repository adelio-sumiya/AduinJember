using AduinJember.DTOs;

namespace AduinJember.Services;

// Kontrak service untuk fitur Woro-Woro atau informasi publik dari admin.
public interface IWoroWoroService
{
    Task<IEnumerable<WoroWoroDto>> GetAllAsync(string? kategori);
    Task<WoroWoroDto> CreateAsync(Guid adminId, CreateWoroWoroRequest request);
    Task<WoroWoroDto> UpdateAsync(Guid id, UpdateWoroWoroRequest request);
    Task DeleteAsync(Guid id);
}
