using YumBlazor.Data;
using YumBlazor.Repository.IRepository;

namespace YumBlazor.Repository;

public class CategoryRepository(ApplicationDbContext dbContext) : ICategoryRepository
{
    public Category Create(Category category)
    {
        dbContext.Categories.Add(category);
        dbContext.SaveChanges();
        return category;
    }

    public Category Update(Category category)
    {
        var dbCategory = dbContext.Categories.FirstOrDefault(x => x.Id == category.Id);
        if (dbCategory != null)
        {
            dbCategory.Name = category.Name;
            dbContext.Categories.Remove(dbCategory);
            dbContext.SaveChanges();
            return dbCategory;
        }

        return category;
    }

    public bool Delete(int id)
    {
        var category = dbContext.Categories.FirstOrDefault(x => x.Id == id);
        if (category != null)
        {
            dbContext.Categories.Remove(category);
            return dbContext.SaveChanges() > 0;
        }

        return false;
    }

    public Category Get(int id)
    {
        return dbContext.Categories.FirstOrDefault(x => x.Id == id) ?? new Category();
    }

    public IEnumerable<Category> GetAll()
    {
        return dbContext.Categories.ToList();
    }
}