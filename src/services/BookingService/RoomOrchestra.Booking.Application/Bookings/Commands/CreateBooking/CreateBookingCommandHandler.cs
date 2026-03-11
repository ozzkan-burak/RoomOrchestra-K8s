using MediatR;
using RoomOrchestra.Booking.Domain.Common;
using RoomOrchestra.Booking.Domain.Entities;
using RoomOrchestra.Booking.Domain.Enums;

namespace RoomOrchestra.Booking.Application.Bookings.Commands.CreateBooking;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, Result<Guid>>
{
  // Repository implementasyonları eklendiğinde buraya enjekte edilecek
  public CreateBookingCommandHandler()
  {
  }

  public async Task<Result<Guid>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
  {
    // 1. Adım: Tarih geçerliliği kontrolü
    if (request.CheckInDate < DateTime.UtcNow.Date)
    {
      return Result<Guid>.Failure("Geçmiş bir tarihe rezervasyon yapılamaz.");
    }

    // 2. Adım: Oda müsaitlik kontrolü (Şimdilik mock, ileride DB'den kontrol edilecek)
    // var isRoomAvailable = await _roomRepository.CheckAvailability(request.RoomId, request.CheckInDate, request.CheckOutDate);
    bool isRoomAvailable = true; // Simülasyon

    if (!isRoomAvailable)
    {
      return Result<Guid>.Failure("Seçili oda bu tarihler arasında müsait değildir.");
    }

    // 3. Adım: Domain Entity oluşturma
    try
    {
      var booking = new Booking(
          Guid.NewGuid(),
          request.UserId,
          request.RoomId,
          request.CheckInDate,
          request.CheckOutDate,
          request.TotalPrice
      );

      // 4. Adım: Kayıt işlemi (Şimdilik mock)
      // await _bookingRepository.AddAsync(booking);

      return Result<Guid>.Success(booking.Id);
    }
    catch (ArgumentException ex)
    {
      // Domain tarafındaki validation hatalarını yakalayıp Result olarak dönüyoruz
      return Result<Guid>.Failure(ex.Message);
    }
  }
}