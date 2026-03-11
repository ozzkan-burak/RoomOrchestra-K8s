namespace RoomOrchestra.Booking.Domain.Enums;

public enum RoomStatus
{
  // Oda rezerve edilebilir durumda
  Available = 1,

  // Oda şu an bir başkası tarafından tutulmuş veya rezerve edilmiş
  Booked = 2,

  // Oda temizlik veya teknik nedenlerle kullanım dışı
  Maintenance = 3
}