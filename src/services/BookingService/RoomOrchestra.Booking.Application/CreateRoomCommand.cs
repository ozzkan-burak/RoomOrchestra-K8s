using MediatR;

namespace RoomOrchestra.Booking.Application.Rooms.Commands.CreateRoom;

// Bir odayı sisteme kaydetmek için gereken verileri içeren Command
public record CreateRoomCommand(
    string RoomNumber,
    decimal BasePrice
) : IRequest<Guid>; // Geriye oluşturulan odanın Id'sini döner