namespace RoomOrchestra.Booking.Domain.Enums;

public enum BookingStatus
{
  // Ödeme veya onay bekliyor
  Pending = 1,

  // Rezervasyon başarıyla tamamlandı
  Confirmed = 2,

  // Kullanıcı veya sistem tarafından iptal edildi
  Cancelled = 3,

  // Konaklama tamamlandı
  Completed = 4
}