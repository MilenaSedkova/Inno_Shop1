using ProductService.Models;

namespace ProductService.Interfaces
{
    public interface IProductRepository
    {
        Task <IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(long id);
        Task<Product> CreateAsync(Product product); 
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteById(long id);
    }
}
