namespace Application.Extensions;

public static class StringNullExtension
{
    public static string? GetValueIfEmpty(this string? value, string? failValue) 
        => string.IsNullOrEmpty(value) ? failValue : value;
}