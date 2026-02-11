using Amazon.Runtime;
using Amazon.S3;
using Application.Common.Interfaces;
using Infrastructure.GarageS3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure;

public static class StorageModule
{
    public static IServiceCollection AddStorage(this IServiceCollection services, IConfiguration configuration)
    {
        // Чтобы это сработало, нужно поставить пакет Microsoft.Extensions.Options.ConfigurationExtensions 
        // Для подгрузки настроек в код приложения и вытаскивания названия бакета
        services.Configure<GarageS3Settings>(configuration.GetSection("GarageS3"));
        
        // Чтобы автоматически подставились параметры в клиент S3
        // services.AddDefaultAWSOptions(configuration.GetAWSOptions("GarageS3"));
        
        // services.AddAWSService<IAmazonS3>(); // Сам клиент S3
        
        services.AddSingleton<IAmazonS3>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<GarageS3Settings>>();
            
            var config = new AmazonS3Config
            {
                ServiceURL           = settings.Value.ServiceURL,
                AuthenticationRegion = settings.Value.Region,
                ForcePathStyle       = settings.Value.ForcePathStyle,
                // UseHttp              = true,
            };

            var accessKey = settings.Value.Credentials?.AccessKey ?? string.Empty;
            var secretKey = settings.Value.Credentials?.SecretKey ?? string.Empty;

            if (string.IsNullOrEmpty(accessKey) || string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("AWS/Garage credentials not found");
            }

            return new AmazonS3Client(accessKey, secretKey, config);
        });
        
        services.AddScoped<IStorageService, GarageStorageService>();
        
        return services;
    }
}