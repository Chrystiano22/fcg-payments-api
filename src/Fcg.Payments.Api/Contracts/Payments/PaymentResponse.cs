using Fcg.Payments.Application.Payments.ProcessOrderPayment;

namespace Fcg.Payments.Api.Contracts.Payments;

public sealed class PaymentResponse
{
    public Guid PedidoId { get; init; }

    public Guid UsuarioId { get; init; }

    public Guid JogoId { get; init; }

    public decimal Preco { get; init; }

    public string Status { get; init; } = string.Empty;

    public string Motivo { get; init; } = string.Empty;

    public DateTime ProcessadoEm { get; init; }

    public static PaymentResponse FromResult(ProcessOrderPaymentResult result)
    {
        return new PaymentResponse
        {
            PedidoId = result.OrderId,
            UsuarioId = result.UserId,
            JogoId = result.GameId,
            Preco = result.Price,
            Status = result.Status,
            Motivo = result.Reason,
            ProcessadoEm = result.ProcessedAt
        };
    }
}
