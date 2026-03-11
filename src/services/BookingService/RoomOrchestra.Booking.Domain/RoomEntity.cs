using RoomOrchestra.Booking.Domain.Enums;

namespace RoomOrchestra.Booking.Domain.Entities;

public class Room
{
  // Odanın benzersiz kimliği
  public Guid Id { get; private set; }

  // Oda numarası (Örn: 101, A-12)
  public string RoomNumber { get; private set; }

  // Gecelik taban fiyat
  public decimal BasePrice { get; private set; }

  // Odanın mevcut durumu
  public RoomStatus Status { get; private set; }

  // Ef Core ve dapper gibi araçlar için boş constructor
  private Room() { }

  // Yeni bir oda oluşturmak için kontrollü constructor
  public Room(Guid id, string roomNumber, decimal basePrice)
  {
    if (string.IsNullOrWhiteSpace(roomNumber))
      throw new ArgumentException("Oda numarası boş olamaz.");

    if (basePrice <= 0)
      throw new ArgumentException("Fiyat sıfır veya negatif olamaz.");

    Id = id;
    RoomNumber = roomNumber;
    BasePrice = basePrice;
    Status = RoomStatus.Available;
  }

  // Odanın durumunu değiştirmek için domain metodu
  public void UpdateStatus(RoomStatus newStatus)
  {
    Status = newStatus;
  }
}