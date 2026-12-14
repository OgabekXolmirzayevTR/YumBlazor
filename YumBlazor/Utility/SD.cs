using YumBlazor.Data;

namespace YumBlazor.Utility;

public static class SD
{
    public const string Role_Admin = "Admin";
    public const string Role_Customer = "Customer";

    public const string StatusPending = "Pending";
    public const string StatusReadyForPickUp = "ReadyForPickUp";
    public const string StatusCompleted = "Completed";
    public const string StatusCancelled = "Cancelled";
    public const string StatusApproved = "Approved";

    public static List<OrderDetail> ConvertShoppingCartListToOrderDetail(List<ShoppingCart> shoppingCarts)
    {
        return shoppingCarts
            .Select(cart =>
                new OrderDetail
                {
                    ProductId = cart.ProductId,
                    Count = cart.Count,
                    Price = Convert.ToDouble(cart.Product.Price),
                    ProductName = cart.Product.Name
                })
            .ToList();
    }
}