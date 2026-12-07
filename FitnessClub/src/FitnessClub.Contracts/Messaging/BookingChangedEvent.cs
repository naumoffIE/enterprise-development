using FitnessClub.Contracts.Dtos.Read;

namespace FitnessClub.Contracts.Messaging;

/// <summary>
/// Событие создания, изменения или удаления бронирования
/// </summary>
/// <param name="EventType">Тип операции</param>
/// <param name="BookingId">Айди бронирования</param>
/// <param name="Booking">Состояние бронирования, если есть</param>
/// <param name="OccurredAt">Время формирования события в UTC</param>
public record BookingChangedEvent(
    string EventType,
    int BookingId,
    BookingDto? Booking,
    DateTime OccurredAt);
