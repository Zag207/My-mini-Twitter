using FluentValidation;
using MyTwitter.Dtos;

namespace MyTwitter.Validators;

public class UpdateUserDtoApiValidator : AbstractValidator<UpdateUserDtoApi>
{
    public  UpdateUserDtoApiValidator()
    {
        RuleFor(x => x.UserName).MaximumLength(150);
        RuleFor(x => x.Email).EmailAddress();
    }
}