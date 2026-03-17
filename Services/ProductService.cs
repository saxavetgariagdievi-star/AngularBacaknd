using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestorantApi.DTOs.ProductDtos;
using RestorantApi.Modules;
using RestorantApi.Repositories;
using RestorantApi.Services.Interfaces;

namespace RestorantApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<Product> _Prodrepository;
        public ProductService(IMapper mapper, IRepository<Product> Prodrepository)
        {
            _mapper = mapper;
            _Prodrepository = Prodrepository;
        }

        public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _Prodrepository.AddAsync(product);   // əvvəlcə əlavə et
            await _Prodrepository.SaveChangesAsync();  // sonra dəyişiklikləri saxla
            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _Prodrepository.GetByIdAsync(id);
            if (product == null) return false;
            _Prodrepository.Delete(product);
            await _Prodrepository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _Prodrepository.Query().Include(x => x.Menu).ToListAsync();
            return _mapper.Map<IEnumerable<ProductResponseDto>>(products);
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _Prodrepository.Query().Include(x => x.Menu).FirstOrDefaultAsync(x => x.Id == id);
            if (product == null) return null;
            return _mapper.Map<ProductResponseDto>(product);

        }

        public async Task<ProductResponseDto?> UpdateAsync(int id, ProductUpdateDto dto)
        {
            var product = await _Prodrepository.GetByIdAsync(id);
            if (product == null) return null;
            _mapper.Map(dto, product);
            _Prodrepository.Update(product);
            await _Prodrepository.SaveChangesAsync();
            return _mapper.Map<ProductResponseDto>(product);
        }
    }
}