using System.Text.Json;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.AI;

public record AiValidationResult<T>(bool IsValid, T? Data, string? ErrorReason = null);

public class AIResponseValidator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AiValidationResult<LessonPlanAiPayload> ValidateLessonPlan(string rawJson, InstructionalModel model)
    {
        if (!TryDeserialize<LessonPlanAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<LessonPlanAiPayload>(false, null, parseError);
        }

        if (string.IsNullOrWhiteSpace(payload.Title))
            return new AiValidationResult<LessonPlanAiPayload>(false, null, "Ders planı başlığı eksik.");

        if (payload.LearningOutcomes.Count == 0)
            return new AiValidationResult<LessonPlanAiPayload>(false, null, "En az bir öğrenme kazanımı gereklidir.");

        if (payload.Phases.Count == 0)
            return new AiValidationResult<LessonPlanAiPayload>(false, null, "En az bir ders aşaması gereklidir.");

        if (model == InstructionalModel.FiveE && payload.Phases.Count < 5)
            return new AiValidationResult<LessonPlanAiPayload>(false, null, "5E ders planı 5 aşama içermelidir.");

        return new AiValidationResult<LessonPlanAiPayload>(true, payload);
    }

    public AiValidationResult<TeachingMethodsAiPayload> ValidateTeachingMethods(string rawJson)
    {
        if (!TryDeserialize<TeachingMethodsAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<TeachingMethodsAiPayload>(false, null, parseError);
        }

        if (payload.RecommendedMethods.Count < 2)
            return new AiValidationResult<TeachingMethodsAiPayload>(false, null, "En az 2 öğretim yöntemi önerilmelidir.");

        foreach (var method in payload.RecommendedMethods)
        {
            if (string.IsNullOrWhiteSpace(method.MethodName) || string.IsNullOrWhiteSpace(method.PedagogicalRationale))
                return new AiValidationResult<TeachingMethodsAiPayload>(false, null, "Yöntem adı ve gerekçesi zorunludur.");

            method.SuitabilityScore = Math.Clamp(method.SuitabilityScore, 1, 100);
        }

        return new AiValidationResult<TeachingMethodsAiPayload>(true, payload);
    }

    public AiValidationResult<ActivityAiPayload> ValidateActivity(string rawJson)
    {
        if (!TryDeserialize<ActivityAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<ActivityAiPayload>(false, null, parseError);
        }

        if (string.IsNullOrWhiteSpace(payload.Title))
            return new AiValidationResult<ActivityAiPayload>(false, null, "Etkinlik başlığı eksik.");

        if (payload.Instructions.Count == 0)
            return new AiValidationResult<ActivityAiPayload>(false, null, "Etkinlik yönergeleri boş olamaz.");

        return new AiValidationResult<ActivityAiPayload>(true, payload);
    }

    public AiValidationResult<MaterialAiPayload> ValidateMaterial(string rawJson)
    {
        if (!TryDeserialize<MaterialAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<MaterialAiPayload>(false, null, parseError);
        }

        if (string.IsNullOrWhiteSpace(payload.Title))
            return new AiValidationResult<MaterialAiPayload>(false, null, "Materyal başlığı eksik.");

        if (payload.Sections.Count == 0)
            return new AiValidationResult<MaterialAiPayload>(false, null, "Materyal en az bir bölüm içermelidir.");

        return new AiValidationResult<MaterialAiPayload>(true, payload);
    }

    private static bool TryDeserialize<T>(string rawJson, out T? result, out string? error)
    {
        result = default;
        error = null;

        if (string.IsNullOrWhiteSpace(rawJson))
        {
            error = "AI yanıtı boş döndü.";
            return false;
        }

        var cleaned = ExtractJsonObject(rawJson);
        try
        {
            result = JsonSerializer.Deserialize<T>(cleaned, JsonOptions);
            if (result is null)
            {
                error = "AI JSON yanıtı çözümlenemedi.";
                return false;
            }
            return true;
        }
        catch (JsonException)
        {
            error = "AI yanıtı geçerli JSON formatında değil.";
            return false;
        }
    }

    private static string ExtractJsonObject(string raw)
    {
        var trimmed = raw.Trim();
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNewline = trimmed.IndexOf('\n');
            if (firstNewline >= 0)
            {
                trimmed = trimmed[(firstNewline + 1)..];
            }
            var closingFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
            if (closingFence >= 0)
            {
                trimmed = trimmed[..closingFence];
            }
            trimmed = trimmed.Trim();
        }

        var startIdx = trimmed.IndexOf('{');
        var endIdx = trimmed.LastIndexOf('}');
        if (startIdx >= 0 && endIdx > startIdx)
        {
            return trimmed[startIdx..(endIdx + 1)];
        }

        return trimmed;
    }
}
