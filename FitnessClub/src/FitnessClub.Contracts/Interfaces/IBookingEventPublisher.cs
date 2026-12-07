using FitnessClub.Contracts.Messaging;

namespace FitnessClub.Contracts.Interfaces;

/// <summary>
/// Публикует события изменения бронирований
/// </summary>
public interface IBookingEventPublisher
{
    /// <summary>
    /// Отправляет событие в брокер сообщений
    /// </summary>
    /// <param name="bookingChangedEvent">Событие изменения брони</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Таска, представляющая асинхронную операцию</returns>
    public Task PublishAsync(BookingChangedEvent bookingChangedEvent, CancellationToken cancellationToken = default);
}
