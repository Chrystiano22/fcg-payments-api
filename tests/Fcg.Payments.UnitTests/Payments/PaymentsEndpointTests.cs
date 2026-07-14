using System.Net;
using System.Net.Http.Json;
using Fcg.Payments.Api.Contracts.Payments;
using Fcg.Payments.Application.Payments;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Fcg.Payments.UnitTests.Payments;

public sealed class PaymentsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public PaymentsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ProcessPayment_WhenOrderIsValid_ReturnsApprovedPayment()
    {
        var request = new ProcessPaymentRequest
        {
            PedidoId = Guid.NewGuid(),
            UsuarioId = Guid.NewGuid(),
            JogoId = Guid.NewGuid(),
            Preco = 49.90m,
            CriadoEm = DateTime.UtcNow
        };
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/pagamentos/processar", request);
        var payment = await response.Content.ReadFromJsonAsync<PaymentResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payment);
        Assert.Equal(request.PedidoId, payment.PedidoId);
        Assert.Equal(PaymentStatus.Approved, payment.Status);
        Assert.Equal("Approved by simulation.", payment.Motivo);
    }
}
