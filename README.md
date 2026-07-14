# FCG PaymentsAPI

Microsservico responsavel pelo processamento simulado de pagamentos da plataforma FIAP Cloud Games.

## Responsabilidades

- Receber `OrderPlacedEvent` por endpoint local ou RabbitMQ/MassTransit.
- Simulacao do processamento de pagamento.
- Publicacao de `PaymentProcessedEvent` por log local ou RabbitMQ/MassTransit.
- Logs claros para demonstracao do fluxo.

## Execucao local

```powershell
dotnet restore
dotnet run --project src/Fcg.Payments.Api --launch-profile http
```

Swagger:

- `http://localhost:5103/swagger`

Health check:

- `http://localhost:5103/health`

Endpoint de processamento:

- `POST http://localhost:5103/pagamentos/processar`

Exemplo de payload:

```json
{
  "pedidoId": "11111111-1111-1111-1111-111111111111",
  "usuarioId": "22222222-2222-2222-2222-222222222222",
  "jogoId": "33333333-3333-3333-3333-333333333333",
  "preco": 49.9,
  "criadoEm": "2026-07-13T00:00:00Z"
}
```

## Validacao

```powershell
dotnet restore
dotnet build --no-restore
dotnet test --no-build --no-restore
```

## Variaveis de ambiente

- `ASPNETCORE_ENVIRONMENT`
- `ASPNETCORE_URLS`
- `PaymentSimulation__DefaultStatus`
- `RabbitMq__Enabled`
- `RabbitMq__Host`
- `RabbitMq__VirtualHost`
- `RabbitMq__Username`
- `RabbitMq__Password`

## Mensageria

- Exchange consumido: `fcg.order-placed`
- Fila consumidora: `payments-order-placed`
- Exchange publicado: `fcg.payment-processed`
- Serializacao com broker: raw JSON, para interoperar com contratos duplicados entre repositorios.
- Retry do consumer: `3` tentativas com intervalo de `5` segundos.
- Para usar RabbitMQ, configure `RabbitMq__Enabled=true`.
