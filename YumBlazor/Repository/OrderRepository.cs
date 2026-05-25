using Microsoft.EntityFrameworkCore;
using YumBlazor.Data;
using YumBlazor.Repository.IRepository;

namespace YumBlazor.Repository;

public class OrderRepository(ApplicationDbContext dbContext) : IOrderRepository
{
    public async Task<OrderHeader> CreateAsync(OrderHeader orderHeader)
    {
        orderHeader.OrderDate = DateTime.Now;
        await dbContext.OrderHeaders.AddAsync(orderHeader);
        await dbContext.SaveChangesAsync();
        return orderHeader;
    }

    public async Task<IEnumerable<OrderHeader>> GetAllAsync(string? userId = null)
    {
        return !string.IsNullOrEmpty(userId)
            ? await dbContext.OrderHeaders.Where(u => u.UserId == userId).ToListAsync()
            : await dbContext.OrderHeaders.ToListAsync();
    }

    public async Task<OrderHeader> GetAsync(int id)
    {
        return await dbContext.OrderHeaders.Include(u => u.OrderDetails).FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<OrderHeader> UpdateStatusAsync(int orderId, string status)
    {
        var orderHeader = dbContext.OrderHeaders.FirstOrDefault(u => u.Id == orderId);
        if (orderHeader != null)
        {
            orderHeader.Status = status;
            await dbContext.SaveChangesAsync();
        }

        return orderHeader;
    }
}