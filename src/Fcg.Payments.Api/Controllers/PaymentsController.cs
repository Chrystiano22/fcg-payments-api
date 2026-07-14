using Fcg.Payments.Api.Contracts.Payments;
using Fcg.Payments.Application.Events;
using Fcg.Payments.Application.Payments.ProcessOrderPayment;
using Microsoft.AspNetCore.Mvc;

namespace Fcg.Payments.Api.Controllers;

[ApiController]
[Route("pagamentos")]
public sealed class PaymentsController : ControllerBase
{
    [HttpPost("processar")]
    [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaymentResponse>> Process(
        [FromBody] ProcessPaymentRequest request,
        [FromServices] IProcessOrderPaymentUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(
            new OrderPlacedEvent(
                request.PedidoId,
                request.UsuarioId,
                request.JogoId,
                request.Preco,
                request.CriadoEm),
            cancellationToken);

        return Ok(PaymentResponse.FromResult(result));
    }
}
