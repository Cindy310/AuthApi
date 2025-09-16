using AuthApi.DTOs.CategoriaDTOs;
using AuthApi.Entidades;
using AuthApi.Interfaces;

namespace AuthApi.Servicios
{

    public class CategoriachService : ICategoriachService
    {
        private readonly ICategoriachRepository _repo;

        public CategoriachService(ICategoriachRepository repo) => _repo = repo;

        public async Task<List<CategoriaResponsechDTO>> GetAllAsync() =>
            (await _repo.GetAllAsync()).Select(x => new CategoriaResponsechDTO
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Descripcion = x.Descripcion
            }).ToList();

        public async Task<CategoriaResponsechDTO?> GetByIdAsync(int id)
        {
            var x = await _repo.GetByIdAsync(id);
            return x == null ? null : new CategoriaResponsechDTO
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Descripcion = x.Descripcion
            };
        }

        public async Task<CategoriaResponsechDTO> CreateAsync(CategoriaCreatechDTO dto)
        {
            var entity = new Categoriach { Nombre = dto.Nombre.Trim(), Descripcion = dto.Descripcion.Trim() };
            var saved = await _repo.AddAsync(entity);
            return new CategoriaResponsechDTO { Id = saved.Id, Nombre = saved.Nombre, Descripcion = saved.Descripcion };
        }

        public async Task<bool> UpdateAsync(int id, CategoriaUpdatechDTO dto)
        {
            var current = await _repo.GetByIdAsync(id);
            if (current == null) return false;
            current.Nombre = dto.Nombre.Trim();
            current.Descripcion = dto.Descripcion.Trim();
            return await _repo.UpdateAsync(current);
        }

        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }

}