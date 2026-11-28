using System.Text.RegularExpressions;

namespace PedagoAI.Business.Privacy;

public interface IPiiSanitizerService
{
    string SanitizeText(string input, IEnumerable<string>? knownIdentifiers = null);
}

public partial class PiiSanitizerService : IPiiSanitizerService
{
    private const string RedactedPlaceholder = "[KISISEL_VERI_GIZLENDI]";

    [GeneratedRegex(@"[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"(?:\+90|0)?\s*\(?5\d{2}\)?[\s\-]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}", RegexOptions.Compiled)]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"\b[1-9]\d{10}\b", RegexOptions.Compiled)]
    private static partial Regex NationalIdRegex();

    [GeneratedRegex(@"\b[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\b", RegexOptions.Compiled)]
    private static partial Regex GuidRegex();

    public string SanitizeText(string input, IEnumerable<string>? knownIdentifiers = null)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var sanitized = EmailRegex().Replace(input, RedactedPlaceholder);
        sanitized = PhoneRegex().Replace(sanitized, RedactedPlaceholder);
        sanitized = NationalIdRegex().Replace(sanitized, RedactedPlaceholder);
        sanitized = GuidRegex().Replace(sanitized, RedactedPlaceholder);

        if (knownIdentifiers is not null)
        {
            foreach (var identifier in knownIdentifiers.Where(i => !string.IsNullOrWhiteSpace(i) && i.Trim().Length >= 2))
            {
                sanitized = Regex.Replace(
                    sanitized,
                    Regex.Escape(identifier.Trim()),
                    RedactedPlaceholder,
                    RegexOptions.IgnoreCase);
            }
        }

        return sanitized;
    }
}
