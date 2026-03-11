using FluentValidation;

namespace DGOL.API.DTOs.Auth;

public record RegisterDto(string Username, string Email, string Password);

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8)
            .Matches("[A-Z]").WithMessage("La password deve contenere almeno una lettera maiuscola.")
            .Matches("[0-9]").WithMessage("La password deve contenere almeno un numero.");
    }
}
