using Fcg.Payments.Application.Events;
using Fcg.Payments.Application.Payments;
using Fcg.Payments.Infrastructure.Events;
using Fcg.Payments.Infrastructure.Messaging;
using Fcg.Payments.Infrastructure.Payments;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fcg.Payments.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = new PaymentSimulationOptions
        {
            DefaultStatus = configuration["PaymentSimulation:DefaultStatus"] ?? "Approved"
        };

        services.AddSingleton(options);
        services.AddScoped<IPaymentProcessor, SimulatedPaymentProcessor>();
        services.AddMessaging(configuration);

        return services;
    }

    private static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var rabbitMqOptions = RabbitMqOptions.FromConfiguration(configuration);

        if (!rabbitMqOptions.Enabled)
        {
            services.AddScoped<IEventPublisher, LoggingEventPublisher>();

            return services;
        }

        services.AddScoped<IEventPublisher, MassTransitEventPublisher>();
        services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.AddConsumer<OrderPlacedConsumer>();

            busConfigurator.UsingRabbitMq((context, rabbitMqConfigurator) =>
            {
                rabbitMqConfigurator.UseRawJsonSerializer(
                    RawSerializerOptions.AddTransportHeaders | RawSerializerOptions.CopyHeaders,
                    isDefault: true);

                rabbitMqConfigurator.Host(
                    rabbitMqOptions.Host,
                    rabbitMqOptions.VirtualHost,
                    hostConfigurator =>
                    {
                        hostConfigurator.Username(rabbitMqOptions.Username);
                        hostConfigurator.Password(rabbitMqOptions.Password);
                    });

                rabbitMqConfigurator.Message<OrderPlacedEvent>(messageConfigurator =>
                    messageConfigurator.SetEntityName(EventNames.OrderPlaced));
                rabbitMqConfigurator.Message<PaymentProcessedEvent>(messageConfigurator =>
                    messageConfigurator.SetEntityName(EventNames.PaymentProcessed));

                rabbitMqConfigurator.ReceiveEndpoint("payments-order-placed", endpointConfigurator =>
                {
                    endpointConfigurator.UseRawJsonDeserializer(RawSerializerOptions.AnyMessageType, isDefault: true);
                    endpointConfigurator.UseMessageRetry(retryConfigurator =>
                        retryConfigurator.Interval(3, TimeSpan.FromSeconds(5)));
                    endpointConfigurator.ConfigureConsumer<OrderPlacedConsumer>(context);
                });
            });
        });

        return services;
    }
}
