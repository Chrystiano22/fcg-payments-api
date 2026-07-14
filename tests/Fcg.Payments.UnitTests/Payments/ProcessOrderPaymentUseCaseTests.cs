using Fcg.Payments.Application.Events;
using Fcg.Payments.Application.Payments;
using Fcg.Payments.Application.Payments.ProcessOrderPayment;

namespace Fcg.Payments.UnitTests.Payments;

public sealed class ProcessOrderPaymentUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_WhenProcessorApprovesOrder_PublishesApprovedPaymentEvent()
    {
        var orderPlacedEvent = CreateOrderPlacedEvent(price: 49.90m);
        var publisher = new CapturingEventPublisher();
        var useCase = new ProcessOrderPaymentUseCase(
            new StubPaymentProcessor(PaymentStatus.Approved, "Approved by test."),
            publisher);

        var result = await useCase.ExecuteAsync(orderPlacedEvent);

        Assert.Equal(PaymentStatus.Approved, result.Status);
        Assert.Equal("Approved by test.", result.Reason);
        Assert.NotNull(publisher.PublishedEvent);
        Assert.Equal(orderPlacedEvent.OrderId, publisher.PublishedEvent.OrderId);
        Assert.Equal(PaymentStatus.Approved, publisher.PublishedEvent.Status);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProcessorRejectsOrder_PublishesRejectedPaymentEvent()
    {
        var orderPlacedEvent = CreateOrderPlacedEvent(price: 0m);
        var publisher = new CapturingEventPublisher();
        var useCase = new ProcessOrderPaymentUseCase(
            new StubPaymentProcessor(PaymentStatus.Rejected, "Price must be positive."),
            publisher);

        var result = await useCase.ExecuteAsync(orderPlacedEvent);

        Assert.Equal(PaymentStatus.Rejected, result.Status);
        Assert.Equal("Price must be positive.", result.Reason);
        Assert.NotNull(publisher.PublishedEvent);
        Assert.Equal(PaymentStatus.Rejected, publisher.PublishedEvent.Status);
    }

    private static OrderPlacedEvent CreateOrderPlacedEvent(decimal price)
    {
        return new OrderPlacedEvent(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            price,
            DateTime.UtcNow);
    }

    private sealed class StubPaymentProcessor : IPaymentProcessor
    {
        private readonly PaymentDecision _decision;

        public StubPaymentProcessor(string status, string reason)
        {
            _decision = new PaymentDecision(status, reason);
        }

        public Task<PaymentDecision> ProcessAsync(
            OrderPlacedEvent orderPlacedEvent,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_decision);
        }
    }

    private sealed class CapturingEventPublisher : IEventPublisher
    {
        public PaymentProcessedEvent? PublishedEvent { get; private set; }

        public Task PublishAsync<TEvent>(
            TEvent @event,
            CancellationToken cancellationToken = default)
            where TEvent : class
        {
            PublishedEvent = @event as PaymentProcessedEvent;

            return Task.CompletedTask;
        }
    }
}
