using AuthApi.Entidades;

namespace AuthApi.Interfaces
{
    public interface ICategoriachRepository
    {
        Task<List<Categoriach>> GetAllAsync();
        Task<Categoriach?> GetByIdAsync(int id);
        Task<Categoriach> AddAsync(Categoriach entity);
        Task<bool> UpdateAsync(Categoriach entity);
        Task<bool> DeleteAsync(int id);
    }
}