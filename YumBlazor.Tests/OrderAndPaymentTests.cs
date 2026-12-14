using Microsoft.AspNetCore.Components;
using Stripe.Checkout;
using YumBlazor.Data;
using YumBlazor.Repository;
using YumBlazor.Services;
using YumBlazor.Utility;

namespace YumBlazor.Tests;

public class OrderAndPaymentTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager() => Initialize("http://localhost/", "http://localhost/");
    }

    private async Task<OrderHeader> CreatePendingOrderAsync(string sessionId, string userId = TestDb.UserId)
    {
        var repo = new OrderRepository(_db.CreateContext());
        return await repo.CreateAsync(new OrderHeader
        {
            UserId = userId,
            Name = "QA",
            Email = "customer@example.test",
            PhoneNumber = "5550100",
            Status = SD.StatusPending,
            OrderTotal = 45,
            SessionId = sessionId,
            OrderDetails = [new OrderDetail { ProductId = 1, ProductName = "Bowl with beef", Price = 45, Count = 1 }]
        });
    }

    private PaymentService CreatePaymentService(out ShoppingCartRepository cartRepository)
    {
        var context = _db.CreateContext();
        cartRepository = new ShoppingCartRepository(context);
        return new PaymentService(new TestNavigationManager(), new OrderRepository(context), cartRepository);
    }

    [Fact]
    public async Task Orders_are_filtered_by_user()
    {
        await CreatePendingOrderAsync("cs_1", TestDb.UserId);
        await CreatePendingOrderAsync("cs_2", TestDb.OtherUserId);
        var repo = new OrderRepository(_db.CreateContext());

        Assert.Single(await repo.GetAllAsync(TestDb.UserId));
        Assert.Equal(2, (await repo.GetAllAsync()).Count());
    }

    [Fact]
    public async Task Order_details_are_loaded_with_the_order()
    {
        var order = await CreatePendingOrderAsync("cs_1");
        var repo = new OrderRepository(_db.CreateContext());

        var loaded = await repo.GetAsync(order.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Bowl with beef", loaded.OrderDetails.Single().ProductName);
    }

    [Fact]
    public async Task Paid_session_approves_the_order_and_clears_the_cart()
    {
        var order = await CreatePendingOrderAsync("cs_paid");
        var payment = CreatePaymentService(out var cart);
        await cart.UpdateCartAsync(TestDb.UserId, 1, 2);

        var result = await payment.ApplyCheckoutSessionAsync(
            new Session { Id = "cs_paid", PaymentStatus = "paid", Status = "complete", PaymentIntentId = "pi_123" });

        Assert.Equal(SD.StatusApproved, result!.Status);
        Assert.Equal("pi_123", result.PaymentIntentId);
        Assert.Equal(order.Id, result.Id);
        Assert.Equal(0, await cart.GetTotalCartCartCountAsync(TestDb.UserId));
    }

    [Fact]
    public async Task Expired_session_cancels_the_order()
    {
        await CreatePendingOrderAsync("cs_expired");
        var payment = CreatePaymentService(out _);

        var result = await payment.ApplyCheckoutSessionAsync(
            new Session { Id = "cs_expired", PaymentStatus = "unpaid", Status = "expired" });

        Assert.Equal(SD.StatusCancelled, result!.Status);
    }

    [Fact]
    public async Task Orders_that_moved_on_are_not_changed_again()
    {
        var order = await CreatePendingOrderAsync("cs_done");
        await new OrderRepository(_db.CreateContext()).UpdateStatusAsync(order.Id, SD.StatusCompleted, "pi_1");
        var payment = CreatePaymentService(out _);

        var result = await payment.ApplyCheckoutSessionAsync(
            new Session { Id = "cs_done", PaymentStatus = "paid", Status = "complete", PaymentIntentId = "pi_2" });

        Assert.Equal(SD.StatusCompleted, result!.Status);
        Assert.Equal("pi_1", result.PaymentIntentId);
    }

    [Fact]
    public async Task Unknown_session_returns_null()
    {
        var payment = CreatePaymentService(out _);

        Assert.Null(await payment.ApplyCheckoutSessionAsync(new Session { Id = "cs_unknown", PaymentStatus = "paid" }));
    }

    [Fact]
    public void Cart_lines_become_order_details_with_current_prices()
    {
        var carts = new List<ShoppingCart>
        {
            new() { ProductId = 1, Count = 2, Product = new Product { Name = "Bowl with beef", Price = 45m } },
            new() { ProductId = 3, Count = 1, Product = new Product { Name = "Mini Tartine Bread", Price = 15.5m } }
        };

        var details = SD.ConvertShoppingCartListToOrderDetail(carts);

        Assert.Collection(details,
            d => { Assert.Equal("Bowl with beef", d.ProductName); Assert.Equal(45, d.Price); Assert.Equal(2, d.Count); },
            d => { Assert.Equal("Mini Tartine Bread", d.ProductName); Assert.Equal(15.5, d.Price); Assert.Equal(1, d.Count); });
    }
}
