using YumBlazor.Data;

namespace YumBlazor.Repository.IRepository;

public interface IProductRepository
{
    public Task<Product> CreateAsync(Product category);
    public Task<Product> UpdateAsync(Product category);
    public Task<bool> DeleteAsync(int id);
    public Task<Product> GetAsync(int id);
    public Task<IEnumerable<Product>> GetAllAsync();
}