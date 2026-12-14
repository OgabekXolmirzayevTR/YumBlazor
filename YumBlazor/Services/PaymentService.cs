using Microsoft.AspNetCore.Components;
using Stripe.Checkout;
using YumBlazor.Data;
using YumBlazor.Repository.IRepository;
using YumBlazor.Utility;

namespace YumBlazor.Services;

public class PaymentService(
    NavigationManager navigationManager,
    IOrderRepository orderRepository,
    IShoppingCartRepository shoppingCartRepository)
{
    private readonly IOrderRepository _orderRepository = orderRepository;

    public Session CreateStripeCheckoutSession(OrderHeader orderHeader)
    {
        var lineItems = orderHeader.OrderDetails
            .Select(order => new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "usd",
                    UnitAmountDecimal = (decimal?)order.Price * 100,  //10.10-> 1010,
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = order.ProductName
                    }

                },
                Quantity = order.Count
            }).ToList();

        var options = new Stripe.Checkout.SessionCreateOptions
        {
            SuccessUrl = $"{navigationManager.BaseUri}order/confirmation/{{CHECKOUT_SESSION_ID}}",
            CancelUrl = $"{navigationManager.BaseUri}cart",
            LineItems = lineItems,
            Mode = "payment",
            CustomerEmail = orderHeader.Email,
        };

        var service = new SessionService();
        var session = service.Create(options);

        return session;
    }

    public async Task<OrderHeader?> CheckPaymentStatusAndUpdateOrder(string sessionId)
    {
        var service = new SessionService();
        var session = await service.GetAsync(sessionId);
        return await ApplyCheckoutSessionAsync(session);
    }

    /// <summary>
    /// Moves the order that belongs to a Stripe Checkout session forward:
    /// paid -> Approved (and the customer's cart is emptied), expired -> Cancelled.
    /// Used by the confirmation page and by the Stripe webhook, so it is safe to call twice.
    /// </summary>
    public async Task<OrderHeader?> ApplyCheckoutSessionAsync(Session session)
    {
        var orderHeader = await _orderRepository.GetOrderBySessionIdAsync(session.Id);
        if (orderHeader is null || orderHeader.Status != SD.StatusPending)
        {
            return orderHeader;
        }

        if (string.Equals(session.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase))
        {
            orderHeader = await _orderRepository.UpdateStatusAsync(orderHeader.Id, SD.StatusApproved, session.PaymentIntentId);
            if (orderHeader is not null)
            {
                await shoppingCartRepository.ClearCartAsync(orderHeader.UserId);
            }
        }
        else if (string.Equals(session.Status, "expired", StringComparison.OrdinalIgnoreCase))
        {
            orderHeader = await _orderRepository.UpdateStatusAsync(orderHeader.Id, SD.StatusCancelled, string.Empty);
        }

        return orderHeader;
    }
}
