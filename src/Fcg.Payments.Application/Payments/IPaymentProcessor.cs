using Fcg.Payments.Application.Events;

namespace Fcg.Payments.Application.Payments;

public interface IPaymentProcessor
{
    Task<PaymentDecision> ProcessAsync(
        OrderPlacedEvent orderPlacedEvent,
        CancellationToken cancellationToken = default);
}
