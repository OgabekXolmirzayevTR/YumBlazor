using Stripe;
using Stripe.Checkout;

namespace YumBlazor.Services;

/// <summary>
/// POST /api/stripe/webhook - Stripe calls this when a Checkout session finishes,
/// so an order is approved even if the customer closes the tab before the
/// confirmation page loads. Needs "StripeWebhookSecret" (whsec_...) in configuration.
/// </summary>
public static class StripeWebhookEndpoint
{
    public static IEndpointRouteBuilder MapStripeWebhook(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/stripe/webhook", HandleAsync).DisableAntiforgery();
        return endpoints;
    }

    private static async Task<IResult> HandleAsync(
        HttpRequest request,
        IConfiguration configuration,
        PaymentService paymentService,
        ILogger<PaymentService> logger)
    {
        var secret = configuration["StripeWebhookSecret"];
        if (string.IsNullOrWhiteSpace(secret))
        {
            logger.LogWarning("Stripe webhook called but StripeWebhookSecret is not configured.");
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }

        var json = await new StreamReader(request.Body).ReadToEndAsync();

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                json,
                request.Headers["Stripe-Signature"],
                secret,
                throwOnApiVersionMismatch: false);
        }
        catch (StripeException ex)
        {
            logger.LogWarning(ex, "Rejected Stripe webhook with an invalid signature.");
            return Results.BadRequest();
        }
        catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or NullReferenceException)
        {
            logger.LogWarning(ex, "Rejected a malformed Stripe webhook payload.");
            return Results.BadRequest();
        }

        switch (stripeEvent.Type)
        {
            case Events.CheckoutSessionCompleted:
            case Events.CheckoutSessionAsyncPaymentSucceeded:
            case Events.CheckoutSessionExpired:
                if (stripeEvent.Data.Object is Session session)
                {
                    var order = await paymentService.ApplyCheckoutSessionAsync(session);
                    logger.LogInformation("Stripe {EventType} for session {SessionId} -> order {OrderId} is {Status}",
                        stripeEvent.Type, session.Id, order?.Id, order?.Status);
                }
                break;
        }

        return Results.Ok();
    }
}
