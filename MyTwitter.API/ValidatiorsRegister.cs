using FluentValidation;
using MyTwitter.Dtos;
using MyTwitter.Validators;

namespace MyTwitter;

public static class ValidatorsRegister
{
    public static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddScoped<IValidator<CreateUserDtoApi>, CreateUserDtoApiValidator>();
        services.AddScoped<IValidator<UpdateUserDtoApi>, UpdateUserDtoApiValidator>();
        
        return services;
    }
}