using System.Text.Json;
using Confluent.Kafka;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Infrastructure.Kafka;

internal sealed class KafkaBookingEventPublisher : IBookingEventPublisher, IDisposable
{
    private const string Topic = "fitnessclub.bookings.v1";
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaBookingEventPublisher> _logger;

    public KafkaBookingEventPublisher(
        IConfiguration configuration,
        ILogger<KafkaBookingEventPublisher> logger)
    {
        _logger = logger;
        var host = configuration["KAFKA_HOST"] ?? "localhost";
        var port = configuration["KAFKA_PORT"] ?? "9092";
        _producer = new ProducerBuilder<string, string>(new ProducerConfig
        {
            BootstrapServers = $"{host}:{port}",
            Acks = Acks.All,
            EnableIdempotence = true
        }).Build();
    }

    public async Task PublishAsync(BookingChangedEvent bookingChangedEvent, CancellationToken cancellationToken = default)
    {
        var message = new Message<string, string>
        {
            Key = bookingChangedEvent.BookingId.ToString(),
            Value = JsonSerializer.Serialize(bookingChangedEvent),
            Headers = [new Header("event-type", System.Text.Encoding.UTF8.GetBytes(bookingChangedEvent.EventType))]
        };

        try
        {
            await _producer.ProduceAsync(Topic, message, cancellationToken);
        }
        catch (Exception exception) when (exception is ProduceException<string, string>)
        {
            _logger.LogError(exception, "Не удалось отправить событие {EventType} в Kafka", bookingChangedEvent.EventType);
            throw;
        }
    }

    public void Dispose() => _producer.Dispose();
}
