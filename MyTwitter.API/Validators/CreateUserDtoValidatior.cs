using FluentValidation;
using MyTwitter.Dtos;

namespace MyTwitter.Validators;

public class CreateUserDtoApiValidator : AbstractValidator<CreateUserDtoApi>
{
    public CreateUserDtoApiValidator()
    {
        RuleFor(x => x.UserName).MaximumLength(150).NotEmpty();
        RuleFor(x => x.Email).EmailAddress().NotEmpty();
        RuleFor(x => x.Password).MinimumLength(8).NotEmpty();
    }
}