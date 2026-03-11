using RoomOrchestra.Booking.Domain.Enums;

namespace RoomOrchestra.Booking.Domain.Entities;

public class Booking
{
  public Guid Id { get; private set; }

  // Rezervasyonu yapan kullanıcı kimliği
  public Guid UserId { get; private set; }

  // Rezerve edilen oda
  public Guid RoomId { get; private set; }

  // Giriş ve Çıkış tarihleri
  public DateTime CheckInDate { get; private set; }
  public DateTime CheckOutDate { get; private set; }

  // Rezervasyon anındaki toplam tutar
  public decimal TotalPrice { get; private set; }

  // Rezervasyonun mevcut durumu
  public BookingStatus Status { get; private set; }

  // İşlemin yapıldığı tarih
  public DateTime CreatedAt { get; private set; }

  private Booking() { }

  public Booking(Guid id, Guid userId, Guid roomId, DateTime checkIn, DateTime checkOut, decimal totalPrice)
  {
    if (checkIn >= checkOut)
      throw new ArgumentException("Giriş tarihi, çıkış tarihinden önce olmalıdır.");

    if (totalPrice <= 0)
      throw new ArgumentException("Toplam tutar sıfırdan büyük olmalıdır.");

    Id = id;
    UserId = userId;
    RoomId = roomId;
    CheckInDate = checkIn;
    CheckOutDate = checkOut;
    TotalPrice = totalPrice;
    Status = BookingStatus.Pending;
    CreatedAt = DateTime.UtcNow;
  }

  // Rezervasyonu onaylamak için metod
  public void ConfirmBooking()
  {
    if (Status != BookingStatus.Pending)
      throw new InvalidOperationException("Sadece beklemedeki rezervasyonlar onaylanabilir.");

    Status = BookingStatus.Confirmed;
  }

  // Rezervasyonu iptal etmek için metod
  public void CancelBooking()
  {
    Status = BookingStatus.Cancelled;
  }
}