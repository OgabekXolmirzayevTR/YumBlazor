using Microsoft.EntityFrameworkCore;
using YumBlazor.Data;
using YumBlazor.Repository.IRepository;

namespace YumBlazor.Repository;

public class CategoryRepository(ApplicationDbContext dbContext) : ICategoryRepository
{
    public async Task<Category> CreateAsync(Category category)
    {
        await dbContext.Categories.AddAsync(category);
        await dbContext.SaveChangesAsync();
        return category;
    }

    public async Task<Category> UpdateAsync(Category category)
    {
        var dbCategory = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == category.Id);
        if (dbCategory != null)
        {
            dbCategory.Name = category.Name;
            dbContext.Categories.Update(dbCategory);
            await dbContext.SaveChangesAsync();
            return dbCategory;
        }

        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        // Products reference their category with cascade delete, so removing a category
        // that still has products would silently delete those products too.
        if (await GetProductCountAsync(id) > 0)
        {
            return false;
        }

        var category = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category != null)
        {
            dbContext.Categories.Remove(category);
            return await dbContext.SaveChangesAsync() > 0;
        }

        return false;
    }

    public async Task<Category> GetAsync(int id)
    {
        return await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id) ?? new Category();
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await dbContext.Categories.ToListAsync();
    }

    public async Task<int> GetProductCountAsync(int categoryId)
    {
        return await dbContext.Products.CountAsync(p => p.CategoryId == categoryId);
    }
}