namespace Fcg.Payments.Application.Payments.ProcessOrderPayment;

public sealed record ProcessOrderPaymentResult(
    Guid OrderId,
    Guid UserId,
    Guid GameId,
    decimal Price,
    string Status,
    string Reason,
    DateTime ProcessedAt);
