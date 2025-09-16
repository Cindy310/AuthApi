using AuthApi.DTOs.CategoriaDTOs;

namespace AuthApi.Interfaces
{
    public interface ICategoriachService
    {
        Task<List<CategoriaResponsechDTO>> GetAllAsync();
        Task<CategoriaResponsechDTO?> GetByIdAsync(int id);
        Task<CategoriaResponsechDTO> CreateAsync(CategoriaCreatechDTO dto);
        Task<bool> UpdateAsync(int id, CategoriaUpdatechDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}