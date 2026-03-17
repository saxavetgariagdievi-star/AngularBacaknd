using RestorantApi.DTOs.MenuDtos;

namespace RestorantApi.Services.Interfaces
{
    public interface IMenuService
    {
        Task<IEnumerable<MenuResponseDto>> GetAllAsync();
        Task<MenuResponseDto?> GetByIdAsync(int id);
        Task<MenuResponseDto> CreateAsync(MenuCreateDto dto);
        Task<MenuResponseDto?> UpdateAsync(int id, MenuUpdateDto dto);
        Task<bool> DeleteAsync(int id);

    }
}