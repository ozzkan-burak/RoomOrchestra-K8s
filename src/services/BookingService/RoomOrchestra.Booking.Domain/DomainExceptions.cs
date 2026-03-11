namespace RoomOrchestra.Booking.Domain.Exceptions;

public class DomainException : Exception
{
  public DomainException(string message) : base(message) { }
}

public class RoomNotAvailableException : DomainException
{
  public RoomNotAvailableException(Guid roomId)
      : base($"Oda {roomId} şu an müsait değil.") { }
}