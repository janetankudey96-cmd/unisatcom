using Microsoft.Extensions.Options;

namespace UniSatCom.Retailer.Api;

public sealed class PortalOptions
{
    public const string SectionName = "Portal";
    public string[] AllowedOrigins { get; init; } = [];
}

public sealed class PortalOptionsValidator : IValidateOptions<PortalOptions>
{
    public ValidateOptionsResult Validate(string? name, PortalOptions options)
    {
        if (options.AllowedOrigins.Length == 0 || options.AllowedOrigins.Any(origin =>
            !Uri.TryCreate(origin, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https") || string.IsNullOrEmpty(uri.Host) ||
            (uri.Scheme == "http" && !uri.IsLoopback) ||
            !string.IsNullOrEmpty(uri.UserInfo) || uri.AbsolutePath != "/" ||
            !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment)))
            return ValidateOptionsResult.Fail("Portal:AllowedOrigins must contain exact HTTP/HTTPS origins without paths or credentials.");

        if (options.AllowedOrigins.Distinct(StringComparer.OrdinalIgnoreCase).Count() != options.AllowedOrigins.Length)
            return ValidateOptionsResult.Fail("Portal:AllowedOrigins must not contain duplicates.");

        return ValidateOptionsResult.Success;
    }
}
