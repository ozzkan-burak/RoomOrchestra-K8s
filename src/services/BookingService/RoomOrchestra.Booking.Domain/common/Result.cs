namespace RoomOrchestra.Booking.Domain.Common;

public class Result<T>
{
  // İşlemin başarı durumu
  public bool IsSuccess { get; }

  // İşlem başarılıysa dönecek olan değer
  public T Value { get; }

  // İşlem başarısızsa dönecek olan hata mesajı
  public string Error { get; }

  // Başarılı ve başarısız durumlar için private constructor
  private Result(bool isSuccess, T value, string error)
  {
    IsSuccess = isSuccess;
    Value = value;
    Error = error;
  }

  // Başarılı sonuç üretmek için static metod
  public static Result<T> Success(T value) => new(true, value, null);

  // Başarısız sonuç üretmek için static metod
  public static Result<T> Failure(string error) => new(false, default, error);
}