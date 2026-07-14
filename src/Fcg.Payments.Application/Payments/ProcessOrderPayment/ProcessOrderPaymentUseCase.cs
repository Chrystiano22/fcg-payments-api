using Fcg.Payments.Application.Events;

namespace Fcg.Payments.Application.Payments.ProcessOrderPayment;

public sealed class ProcessOrderPaymentUseCase : IProcessOrderPaymentUseCase
{
    private readonly IPaymentProcessor _paymentProcessor;
    private readonly IEventPublisher _eventPublisher;

    public ProcessOrderPaymentUseCase(
        IPaymentProcessor paymentProcessor,
        IEventPublisher? eventPublisher = null)
    {
        _paymentProcessor = paymentProcessor;
        _eventPublisher = eventPublisher ?? new NullEventPublisher();
    }

    public async Task<ProcessOrderPaymentResult> ExecuteAsync(
        OrderPlacedEvent orderPlacedEvent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderPlacedEvent);

        var decision = await _paymentProcessor.ProcessAsync(orderPlacedEvent, cancellationToken);
        var processedAt = DateTime.UtcNow;
        var paymentProcessedEvent = new PaymentProcessedEvent(
            orderPlacedEvent.OrderId,
            orderPlacedEvent.UserId,
            orderPlacedEvent.GameId,
            orderPlacedEvent.Price,
            decision.Status,
            processedAt);

        await _eventPublisher.PublishAsync(paymentProcessedEvent, cancellationToken);

        return new ProcessOrderPaymentResult(
            orderPlacedEvent.OrderId,
            orderPlacedEvent.UserId,
            orderPlacedEvent.GameId,
            orderPlacedEvent.Price,
            decision.Status,
            decision.Reason,
            processedAt);
    }
}
