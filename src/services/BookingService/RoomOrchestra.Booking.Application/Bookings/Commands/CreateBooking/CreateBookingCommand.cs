using MediatR;
using RoomOrchestra.Booking.Domain.Common;

namespace RoomOrchestra.Booking.Application.Bookings.Commands.CreateBooking;

// IRequest tipini Result<Guid> olarak belirleyerek dönüş tipini sarmalıyoruz
public record CreateBookingCommand(
    Guid UserId,
    Guid RoomId,
    DateTime CheckInDate,
    DateTime CheckOutDate,
    decimal TotalPrice
) : IRequest<Result<Guid>>;