using ProductService.DTO;
using ProductService.Models;

namespace ProductService.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDTO>> GetAllAsync();
        Task <ProductDTO?> GetByIdAsync(long id);
        Task<ProductDTO> CreateProductAsync(ProductDTO product);
        Task<bool> UpdateAsync(ProductDTO product);
        Task<bool> DeleteAsync(long id);
    }
}
 