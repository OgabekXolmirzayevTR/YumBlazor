using Microsoft.AspNetCore.Components;
using Stripe.Checkout;
using YumBlazor.Data;
using YumBlazor.Repository.IRepository;
using YumBlazor.Utility;

namespace YumBlazor.Services;

public class PaymentService(NavigationManager navigationManager, IOrderRepository orderRepository)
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
        OrderHeader? orderHeader = await _orderRepository.GetOrderBySessionIdAsync(sessionId);
        if (orderHeader is null)
        {
            return null;
        }

        var service = new SessionService();
        var session = await service.GetAsync(sessionId);
        if (string.Equals(session.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase)
            && orderHeader.Status == SD.StatusPending)
        {
            orderHeader = await _orderRepository.UpdateStatusAsync(orderHeader.Id, SD.StatusApproved, session.PaymentIntentId);
        }
        return orderHeader;
    }
}