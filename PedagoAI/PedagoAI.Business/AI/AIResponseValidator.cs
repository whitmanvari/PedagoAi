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

    public AiValidationResult<QuizAiPayload> ValidateQuiz(string rawJson)
    {
        if (!TryDeserialize<QuizAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<QuizAiPayload>(false, null, parseError);
        }

        if (string.IsNullOrWhiteSpace(payload.Title))
            return new AiValidationResult<QuizAiPayload>(false, null, "Quiz başlığı eksik.");

        if (payload.Questions.Count == 0)
            return new AiValidationResult<QuizAiPayload>(false, null, "Quiz en az bir soru içermelidir.");

        foreach (var q in payload.Questions)
        {
            if (string.IsNullOrWhiteSpace(q.QuestionText))
                return new AiValidationResult<QuizAiPayload>(false, null, "Boş soru metni tespit edildi.");

            if (!Enum.TryParse<QuestionType>(q.QuestionType, true, out var parsedType))
                q.QuestionType = QuestionType.MultipleChoice.ToString();
            else
                q.QuestionType = parsedType.ToString();

            if (!Enum.TryParse<DifficultyLevel>(q.Difficulty, true, out var parsedDiff))
                q.Difficulty = DifficultyLevel.Medium.ToString();
            else
                q.Difficulty = parsedDiff.ToString();

            if (!Enum.TryParse<BloomLevel>(q.BloomLevel, true, out var parsedBloom))
                q.BloomLevel = BloomLevel.Understand.ToString();
            else
                q.BloomLevel = parsedBloom.ToString();

            if (q.Points <= 0)
                q.Points = 10;

            var effectiveType = Enum.Parse<QuestionType>(q.QuestionType);
            if (effectiveType == QuestionType.MultipleChoice)
            {
                q.Options = q.Options.Where(o => !string.IsNullOrWhiteSpace(o)).Select(o => o.Trim()).ToList();
                if (q.Options.Count < 2)
                    return new AiValidationResult<QuizAiPayload>(false, null, "Çoktan seçmeli sorularda en az 2 seçenek olmalıdır.");

                q.CorrectAnswer = ResolveMatchingOption(q.CorrectAnswer, q.Options);
            }
            else if (effectiveType == QuestionType.TrueFalse)
            {
                q.Options = ["Doğru", "Yanlış"];
                var norm = (q.CorrectAnswer ?? string.Empty).Trim().ToLowerInvariant();
                q.CorrectAnswer = norm is "true" or "doğru" or "dogru" ? "Doğru" : "Yanlış";
            }
            else
            {
                q.Options = new List<string>();
                if (string.IsNullOrWhiteSpace(q.CorrectAnswer))
                    q.CorrectAnswer = "Öğretmen değerlendirmesi";
            }
        }

        return new AiValidationResult<QuizAiPayload>(true, payload);
    }

    public AiValidationResult<MisconceptionAnalysisAiPayload> ValidateMisconceptionAnalysis(string rawJson)
    {
        if (!TryDeserialize<MisconceptionAnalysisAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<MisconceptionAnalysisAiPayload>(false, null, parseError);
        }

        if (string.IsNullOrWhiteSpace(payload.OverallSummary))
            return new AiValidationResult<MisconceptionAnalysisAiPayload>(false, null, "Genel özet alanı eksik.");

        if (string.IsNullOrWhiteSpace(payload.StudentConstructiveFeedback))
            payload.StudentConstructiveFeedback = payload.OverallSummary;

        foreach (var item in payload.Misconceptions)
        {
            var sev = (item.Severity ?? string.Empty).Trim();
            if (!sev.Equals("High", StringComparison.OrdinalIgnoreCase)
                && !sev.Equals("Medium", StringComparison.OrdinalIgnoreCase)
                && !sev.Equals("Low", StringComparison.OrdinalIgnoreCase))
            {
                item.Severity = "Medium";
            }
        }

        return new AiValidationResult<MisconceptionAnalysisAiPayload>(true, payload);
    }

    public AiValidationResult<PedagogicalRecommendationAiPayload> ValidatePedagogicalRecommendation(string rawJson)
    {
        if (!TryDeserialize<PedagogicalRecommendationAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<PedagogicalRecommendationAiPayload>(false, null, parseError);
        }

        if (string.IsNullOrWhiteSpace(payload.OverallAssessment))
            return new AiValidationResult<PedagogicalRecommendationAiPayload>(false, null, "Genel değerlendirme alanı eksik.");

        if (payload.Recommendations.Count == 0)
            return new AiValidationResult<PedagogicalRecommendationAiPayload>(false, null, "En az bir pedagojik öneri üretilmelidir.");

        foreach (var item in payload.Recommendations)
        {
            if (string.IsNullOrWhiteSpace(item.TargetArea) || string.IsNullOrWhiteSpace(item.SuggestedAction))
                return new AiValidationResult<PedagogicalRecommendationAiPayload>(false, null, "Öneri hedef alanı ve eylem açıklaması zorunludur.");

            var prio = (item.Priority ?? string.Empty).Trim();
            if (prio.Equals("High", StringComparison.OrdinalIgnoreCase))
                item.Priority = "High";
            else if (prio.Equals("Low", StringComparison.OrdinalIgnoreCase))
                item.Priority = "Low";
            else
                item.Priority = "Medium";

            if (!Enum.TryParse<InstructionalModel>(item.RecommendedInstructionalModel, true, out var parsedModel))
            {
                item.RecommendedInstructionalModel = InstructionalModel.FiveE.ToString();
            }
            else
            {
                item.RecommendedInstructionalModel = parsedModel.ToString();
            }

            if (string.IsNullOrWhiteSpace(item.EvidenceFromMetrics))
                item.EvidenceFromMetrics = "Sınıf ölçme ve geri bildirim verileri üzerinden belirlenmiştir.";
        }

        return new AiValidationResult<PedagogicalRecommendationAiPayload>(true, payload);
    }

    public AiValidationResult<SocraticReplyAiPayload> ValidateSocraticReply(string rawJson)
    {
        if (!TryDeserialize<SocraticReplyAiPayload>(rawJson, out var payload, out var parseError) || payload is null)
        {
            return new AiValidationResult<SocraticReplyAiPayload>(false, null, parseError);
        }

        if (string.IsNullOrWhiteSpace(payload.GuidanceMessage))
            return new AiValidationResult<SocraticReplyAiPayload>(false, null, "Sokratik rehberlik mesajı boş olamaz.");

        if (string.IsNullOrWhiteSpace(payload.GuidingQuestion))
            payload.GuidingQuestion = "Bu adımda elindeki temel kavramı kendi cümlelerinle nasıl özetlersin?";

        payload.HintLevel = Math.Clamp(payload.HintLevel, 1, 3);
        return new AiValidationResult<SocraticReplyAiPayload>(true, payload);
    }

    private static string ResolveMatchingOption(string? correctAnswer, List<string> options)
    {
        if (string.IsNullOrWhiteSpace(correctAnswer))
            return options[0];

        var trimmed = correctAnswer.Trim();
        var exact = options.FirstOrDefault(o => string.Equals(o, trimmed, StringComparison.OrdinalIgnoreCase));
        if (exact is not null) return exact;

        if (trimmed.Length == 1 && char.IsLetter(trimmed[0]))
        {
            var idx = char.ToUpperInvariant(trimmed[0]) - 'A';
            if (idx >= 0 && idx < options.Count) return options[idx];
        }

        var prefixMatch = options.FirstOrDefault(o => o.StartsWith(trimmed, StringComparison.OrdinalIgnoreCase));
        return prefixMatch ?? options[0];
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
