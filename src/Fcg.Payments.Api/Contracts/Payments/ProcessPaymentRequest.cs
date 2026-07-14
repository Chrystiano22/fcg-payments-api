namespace Fcg.Payments.Api.Contracts.Payments;

public sealed class ProcessPaymentRequest
{
    public Guid PedidoId { get; init; }

    public Guid UsuarioId { get; init; }

    public Guid JogoId { get; init; }

    public decimal Preco { get; init; }

    public DateTime CriadoEm { get; init; }
}
