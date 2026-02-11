using Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MyTwitter.API.TestsAPI;

public static class TestS3Endpoints
{
    public static void MapTestS3Endpoints(this IEndpointRouteBuilder api)
    {
        var group = api.MapGroup("/test-s3")
            .WithTags("testS3")
            .DisableAntiforgery();

        group.MapPost("/upload", async (
            IFormFile file,
            IStorageService storageService,
            CancellationToken ct) =>
        {
            if (file.Length == 0)
                return Results.BadRequest("File is empty");

            var mediaAttch = await storageService.UploadMediaAsync(
                file.OpenReadStream(),
                file.FileName,
                "files",
                0,
                file.ContentType,
                ct);

            return Results.Ok(mediaAttch);
        });

        group.MapDelete("/delete/{keyS3}", async (
            string keyS3,
            IStorageService storageService,
            CancellationToken ct = default) =>
        {
            await storageService.DeleteMediaAsync(keyS3, ct);
            return Results.Ok();
        });

        group.MapGet("/getURL/{keyS3}", async (
            string keyS3,
            IStorageService storageService,
            CancellationToken ct = default
        ) =>
        {
            string url = await storageService.GetPresignedUrlAsync(keyS3, TimeSpan.FromDays(1), ct);
            return Results.Ok(url);
        });
    }
}