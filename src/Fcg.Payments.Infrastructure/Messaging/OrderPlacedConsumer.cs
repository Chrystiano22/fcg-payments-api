using Fcg.Payments.Application.Events;
using Fcg.Payments.Application.Payments.ProcessOrderPayment;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Fcg.Payments.Infrastructure.Messaging;

public sealed class OrderPlacedConsumer : IConsumer<OrderPlacedEvent>
{
    private readonly IProcessOrderPaymentUseCase _useCase;
    private readonly ILogger<OrderPlacedConsumer> _logger;

    public OrderPlacedConsumer(
        IProcessOrderPaymentUseCase useCase,
        ILogger<OrderPlacedConsumer> logger)
    {
        _useCase = useCase;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
    {
        var result = await _useCase.ExecuteAsync(context.Message, context.CancellationToken);

        _logger.LogInformation(
            "OrderPlacedEvent consumed for order {OrderId}. Payment status: {Status}.",
            result.OrderId,
            result.Status);
    }
}
