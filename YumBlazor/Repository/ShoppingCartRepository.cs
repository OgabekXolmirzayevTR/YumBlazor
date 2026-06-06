using Microsoft.EntityFrameworkCore;
using YumBlazor.Data;
using YumBlazor.Repository.IRepository;

namespace YumBlazor.Repository;

public class ShoppingCartRepository(ApplicationDbContext dbContext) : IShoppingCartRepository
{
    public async Task<bool> UpdateCartAsync(string userId, int productId, int updateBy)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return false;
        }

        var cart = await dbContext.ShoppingCarts.FirstOrDefaultAsync(u => u.UserId == userId && u.ProductId == productId);
        if (cart == null)
        {
            cart = new ShoppingCart
            {
                UserId = userId,
                ProductId = productId,
                Count = updateBy
            };

            await dbContext.ShoppingCarts.AddAsync(cart);
        }
        else
        {
            cart.Count += updateBy;
            if (cart.Count <= 0)
            {
                dbContext.ShoppingCarts.Remove(cart);
            }
        }

        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<ShoppingCart>> GetAllAsync(string? userId)
    {
        return await dbContext.ShoppingCarts.Where(u => u.UserId == userId).Include(u => u.Product).ToListAsync();
    }

    public async Task<bool> ClearCartAsync(string? userId)
    {
        var cartItems = await dbContext.ShoppingCarts.Where(u => u.UserId == userId).ToListAsync();
        dbContext.ShoppingCarts.RemoveRange(cartItems);
        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<int> GetTotalCartCartCountAsync(string? userId)
    {
        var cartItems = await dbContext.ShoppingCarts.Where(u => u.UserId == userId).SumAsync(item => item.Count);
        return cartItems;
    }
}
