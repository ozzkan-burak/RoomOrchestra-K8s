using FluentValidation;

namespace RoomOrchestra.Booking.Application.Rooms.Commands.CreateRoom;

public class CreateRoomCommandValidator : AbstractValidator<CreateRoomCommand>
{
  public CreateRoomCommandValidator()
  {
    RuleFor(v => v.RoomNumber)
        .NotEmpty().WithMessage("Oda numarası gereklidir.")
        .MaximumLength(10).WithMessage("Oda numarası 10 karakterden uzun olamaz.");

    RuleFor(v => v.BasePrice)
        .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
  }
}