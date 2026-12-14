using YumBlazor.Data;
using YumBlazor.Repository;

namespace YumBlazor.Tests;

public class CategoryRepositoryTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Category_with_products_is_not_deleted()
    {
        var repo = new CategoryRepository(_db.CreateContext());

        var deleted = await repo.DeleteAsync(1); // has 2 products

        Assert.False(deleted);
        Assert.Equal(2, await repo.GetProductCountAsync(1));
        using var context = _db.CreateContext();
        Assert.Equal(3, context.Products.Count()); // cascade did not run
    }

    [Fact]
    public async Task Empty_category_is_deleted()
    {
        var repo = new CategoryRepository(_db.CreateContext());

        var deleted = await repo.DeleteAsync(3); // no products

        Assert.True(deleted);
        Assert.DoesNotContain(await repo.GetAllAsync(), c => c.Id == 3);
    }

    [Fact]
    public async Task Create_and_update_change_the_name()
    {
        var repo = new CategoryRepository(_db.CreateContext());

        var created = await repo.CreateAsync(new Category { Name = "Drinks" });
        await repo.UpdateAsync(new Category { Id = created.Id, Name = "Cold drinks" });

        Assert.Equal("Cold drinks", (await repo.GetAsync(created.Id)).Name);
    }
}
