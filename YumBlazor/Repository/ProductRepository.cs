using Microsoft.EntityFrameworkCore;
using YumBlazor.Data;
using YumBlazor.Repository.IRepository;

namespace YumBlazor.Repository;

public class ProductRepository(
    ApplicationDbContext dbContext,
    IWebHostEnvironment webHostEnvironment)
    : IProductRepository
{
    public async Task<Product> CreateAsync(Product product)
    {
        await dbContext.Products.AddAsync(product);
        await dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        var dbProduct = await dbContext.Products.FirstOrDefaultAsync(x => x.Id == product.Id);
        if (dbProduct != null)
        {
            dbProduct.Name = product.Name;
            dbProduct.Price = product.Price;
            dbProduct.Description = product.Description;
            dbProduct.SpecialTag = product.SpecialTag;
            dbProduct.CategoryId = product.CategoryId;
            dbProduct.ImageUrl = product.ImageUrl;
            dbContext.Products.Update(dbProduct);
            await dbContext.SaveChangesAsync();
            return dbProduct;
        }

        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (product != null)
        {
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var imagePath = Path.Combine(webHostEnvironment.WebRootPath, product.ImageUrl.TrimStart('/'));
                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }

            dbContext.Products.Remove(product);
            return await dbContext.SaveChangesAsync() > 0;
        }

        return false;
    }

    public async Task<Product> GetAsync(int id)
    {
        return await dbContext.Products.FirstOrDefaultAsync(x => x.Id == id) ?? new Product();
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await dbContext.Products.Include(x => x.Category).ToListAsync();
    }
}