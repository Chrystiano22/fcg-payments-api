using Fcg.Payments.Application.Events;

namespace Fcg.Payments.Application.Payments.ProcessOrderPayment;

public interface IProcessOrderPaymentUseCase
{
    Task<ProcessOrderPaymentResult> ExecuteAsync(
        OrderPlacedEvent orderPlacedEvent,
        CancellationToken cancellationToken = default);
}
