namespace PedagoAI.Business.Options;

public class AiOptions
{
    public const string SectionName = "Ai";

    public string Provider { get; set; } = "GeminiOpenAICompatible";
    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/openai/";
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-3.8-flash";
    public int TimeoutSeconds { get; set; } = 120;
    public bool IncludeDetailedErrors { get; set; }
}
