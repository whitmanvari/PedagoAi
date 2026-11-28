namespace PedagoAI.Business.Options;

public class AiOptions
{
    public const string SectionName = "Ai";

    public string Provider { get; set; } = "GeminiOpenAICompatible";
    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/openai/";
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-3.8-flash";
    public List<string> FallbackModels { get; set; } =
    [
        "gemini-2.5-flash-lite",
        "gemini-2.0-flash",
        "gemini-2.0-flash-lite"
    ];
    public int TimeoutSeconds { get; set; } = 120;
    public int PerAttemptTimeoutSeconds { get; set; } = 25;
    public int MaxOutputTokens { get; set; } = 4096;
    public bool IncludeDetailedErrors { get; set; }
}
