using FitnessClub.Contracts.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

public static class DependencyInjection
{
    public static IServiceCollection AddKafka(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IBookingEventPublisher>(serviceProvider =>
            new KafkaBookingEventPublisher(
                configuration,
                serviceProvider.GetRequiredService<ILogger<KafkaBookingEventPublisher>>()));
        return services;
    }
}
