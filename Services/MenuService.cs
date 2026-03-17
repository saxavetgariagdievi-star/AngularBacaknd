using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestorantApi.DTOs.MenuDtos;
using RestorantApi.Modules;
using RestorantApi.Repositories;
using RestorantApi.Services.Interfaces;

namespace RestorantApi.Services
{
    public class MenuService : IMenuService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<Menu> _repository;
        public MenuService(IRepository<Menu> repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<MenuResponseDto> CreateAsync(MenuCreateDto dto)
        {
            var menu = _mapper.Map<Menu>(dto);
            await _repository.AddAsync(menu);
            await _repository.SaveChangesAsync();
            return _mapper.Map<MenuResponseDto>(menu);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var menu = await _repository.GetByIdAsync(id);
            if (menu == null) return false;
            _repository.Delete(menu);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MenuResponseDto>> GetAllAsync()
        {
            var menus = await _repository.Query().Include(c => c.Products).ToListAsync();
            return _mapper.Map<IEnumerable<MenuResponseDto>>(menus);
        }

        public async Task<MenuResponseDto?> GetByIdAsync(int id)
        {
            var menu = await _repository.Query().Include(c => c.Products).FirstOrDefaultAsync(x => x.Id == id);
            if (menu == null) return null;
            return _mapper.Map<MenuResponseDto>(menu);
        }

        public async Task<MenuResponseDto?> UpdateAsync(int id, MenuUpdateDto dto)
        {
            var menu = await _repository.GetByIdAsync(id);
            if (menu == null) return null;
            _mapper.Map(dto, menu);
            _repository.Update(menu);
            await _repository.SaveChangesAsync();
            return _mapper.Map<MenuResponseDto>(menu);
        }
    }
}