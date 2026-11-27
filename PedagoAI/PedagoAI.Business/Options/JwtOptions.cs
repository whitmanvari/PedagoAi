namespace PedagoAI.Business.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "PedagoAI.WebAPI";
    public string Audience { get; set; } = "PedagoAI.Client";
    public int ExpiryMinutes { get; set; } = 60;
}
