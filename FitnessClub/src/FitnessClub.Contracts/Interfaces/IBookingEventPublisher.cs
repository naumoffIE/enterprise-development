using FitnessClub.Contracts.Messaging;

namespace FitnessClub.Contracts.Interfaces;

/// <summary>Публикует события изменения бронирований.</summary>
public interface IBookingEventPublisher
{
    /// <summary>Отправляет событие в брокер сообщений.</summary>
    public Task PublishAsync(BookingChangedEvent @event, CancellationToken cancellationToken = default);
}
