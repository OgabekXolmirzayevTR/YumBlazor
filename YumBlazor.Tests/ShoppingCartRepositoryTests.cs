using YumBlazor.Repository;

namespace YumBlazor.Tests;

public class ShoppingCartRepositoryTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Adding_a_product_creates_a_cart_line()
    {
        var repo = new ShoppingCartRepository(_db.CreateContext());

        var result = await repo.UpdateCartAsync(TestDb.UserId, productId: 1, updateBy: 1);

        Assert.True(result);
        var cart = (await repo.GetAllAsync(TestDb.UserId)).Single();
        Assert.Equal(1, cart.ProductId);
        Assert.Equal(1, cart.Count);
        Assert.Equal("Bowl with beef", cart.Product.Name);
    }

    [Fact]
    public async Task Adding_the_same_product_again_increases_the_count()
    {
        var repo = new ShoppingCartRepository(_db.CreateContext());

        await repo.UpdateCartAsync(TestDb.UserId, 1, 1);
        await repo.UpdateCartAsync(TestDb.UserId, 1, 2);

        Assert.Equal(3, (await repo.GetAllAsync(TestDb.UserId)).Single().Count);
    }

    [Fact]
    public async Task Decreasing_to_zero_removes_the_line()
    {
        var repo = new ShoppingCartRepository(_db.CreateContext());
        await repo.UpdateCartAsync(TestDb.UserId, 1, 2);

        await repo.UpdateCartAsync(TestDb.UserId, 1, -100000); // "Remove" button

        Assert.Empty(await repo.GetAllAsync(TestDb.UserId));
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_to_cart()
    {
        var repo = new ShoppingCartRepository(_db.CreateContext());

        Assert.False(await repo.UpdateCartAsync("", 1, 1));
    }

    [Fact]
    public async Task Total_count_sums_quantities_for_one_user_only()
    {
        var repo = new ShoppingCartRepository(_db.CreateContext());
        await repo.UpdateCartAsync(TestDb.UserId, 1, 2);
        await repo.UpdateCartAsync(TestDb.UserId, 3, 1);
        await repo.UpdateCartAsync(TestDb.OtherUserId, 2, 5);

        Assert.Equal(3, await repo.GetTotalCartCartCountAsync(TestDb.UserId));
        Assert.Equal(5, await repo.GetTotalCartCartCountAsync(TestDb.OtherUserId));
    }

    [Fact]
    public async Task Clearing_a_cart_keeps_other_users_carts()
    {
        var repo = new ShoppingCartRepository(_db.CreateContext());
        await repo.UpdateCartAsync(TestDb.UserId, 1, 1);
        await repo.UpdateCartAsync(TestDb.OtherUserId, 2, 1);

        await repo.ClearCartAsync(TestDb.UserId);

        Assert.Empty(await repo.GetAllAsync(TestDb.UserId));
        Assert.Single(await repo.GetAllAsync(TestDb.OtherUserId));
    }
}
