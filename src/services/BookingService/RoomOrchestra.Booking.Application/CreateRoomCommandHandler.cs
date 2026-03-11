using MediatR;
using RoomOrchestra.Booking.Domain.Entities;
// İleride Infrastructure katmanında implement edilecek olan arayüz
// public interface IRoomRepository { Task AddAsync(Room room); }

namespace RoomOrchestra.Booking.Application.Rooms.Commands.CreateRoom;

public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, Guid>
{
  // Repository arayüzü henüz tanımlanmadı, şimdilik mantığı kuruyoruz
  public CreateRoomCommandHandler()
  {
  }

  public async Task<Guid> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
  {
    // Domain entity'sini oluşturuyoruz (İş kuralları constructor içinde çalışır)
    var room = new Room(
        Guid.NewGuid(),
        request.RoomNumber,
        request.BasePrice
    );

    // TODO: Repository üzerinden veritabanına kaydetme işlemi yapılacak
    // await _roomRepository.AddAsync(room);

    return room.Id;
  }
}