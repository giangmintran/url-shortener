using System.Text.RegularExpressions;

namespace UrlShortener.Application.Features.CreateShortUrl
{
    public static partial class Validator
    {
        private const int MaxUrlLength = 2048;
        private const int MinCodeLength = 4;
        private const int MaxCodeLength = 16;

        [GeneratedRegex("^[a-zA-Z0-9_-]+$")]
        private static partial Regex ShortCodeRegex();

        public static IReadOnlyList<string> Validate(Command command)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(command.OriginalUrl))
            {
                errors.Add("OriginalUrl is required.");
                return errors;
            }

            if (command.OriginalUrl.Length > MaxUrlLength)
            {
                errors.Add($"OriginalUrl exceeds max length {MaxUrlLength}.");
            }

            if (!Uri.TryCreate(command.OriginalUrl, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                errors.Add("OriginalUrl must be an absolute http/https URL.");
            }

            if (!string.IsNullOrWhiteSpace(command.CustomCode))
            {
                var code = command.CustomCode.Trim();

                if (code.Length is < MinCodeLength or > MaxCodeLength)
                {
                    errors.Add($"CustomCode length must be between {MinCodeLength} and {MaxCodeLength}.");
                }

                if (!ShortCodeRegex().IsMatch(code))
                {
                    errors.Add("CustomCode must contain only letters, numbers, '-' or '_'.");
                }
            }

            if (command.ExpiresAtUtc.HasValue && command.ExpiresAtUtc.Value <= DateTimeOffset.UtcNow)
            {
                errors.Add("ExpiresAtUtc must be in the future.");
            }

            return errors;
        }
    }
}
