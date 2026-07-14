using Fcg.Payments.Application.Payments.ProcessOrderPayment;
using Microsoft.Extensions.DependencyInjection;

namespace Fcg.Payments.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProcessOrderPaymentUseCase, ProcessOrderPaymentUseCase>();

        return services;
    }
}
