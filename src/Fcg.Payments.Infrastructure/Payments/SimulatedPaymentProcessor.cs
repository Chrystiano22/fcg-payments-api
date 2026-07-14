using Fcg.Payments.Application.Events;
using Fcg.Payments.Application.Payments;
using Microsoft.Extensions.Logging;

namespace Fcg.Payments.Infrastructure.Payments;

public sealed class SimulatedPaymentProcessor : IPaymentProcessor
{
    private readonly PaymentSimulationOptions _options;
    private readonly ILogger<SimulatedPaymentProcessor> _logger;

    public SimulatedPaymentProcessor(
        PaymentSimulationOptions options,
        ILogger<SimulatedPaymentProcessor> logger)
    {
        _options = options;
        _logger = logger;
    }

    public Task<PaymentDecision> ProcessAsync(
        OrderPlacedEvent orderPlacedEvent,
        CancellationToken cancellationToken = default)
    {
        if (orderPlacedEvent.Price <= 0)
        {
            _logger.LogInformation(
                "Payment rejected for order {OrderId}: price must be positive.",
                orderPlacedEvent.OrderId);

            return Task.FromResult(new PaymentDecision(
                PaymentStatus.Rejected,
                "Price must be positive."));
        }

        if (string.Equals(_options.DefaultStatus, PaymentStatus.Rejected, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation(
                "Payment rejected for order {OrderId} by simulation configuration.",
                orderPlacedEvent.OrderId);

            return Task.FromResult(new PaymentDecision(
                PaymentStatus.Rejected,
                "Rejected by simulation configuration."));
        }

        _logger.LogInformation(
            "Payment approved for order {OrderId}.",
            orderPlacedEvent.OrderId);

        return Task.FromResult(new PaymentDecision(
            PaymentStatus.Approved,
            "Approved by simulation."));
    }
}
