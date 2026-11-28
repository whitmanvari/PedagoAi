using System.Text.Json;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.Services.Assessment;

public class BloomLevelStat
{
    public string BloomLevel { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}

public class BloomSummary
{
    public int TotalQuestions { get; set; }
    public double HigherOrderPercentage { get; set; }
    public List<BloomLevelStat> Distribution { get; set; } = new();
}

public record QuestionGradingOutcome(bool? IsCorrect, decimal AwardedPoints);

public class DeterministicGradingEngine
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public QuestionGradingOutcome GradeAnswer(Question question, string studentAnswer)
    {
        if (question.QuestionType == QuestionType.ShortAnswer)
        {
            return new QuestionGradingOutcome(null, 0m);
        }

        var normalizedStudent = NormalizeAnswer(studentAnswer);
        var normalizedCorrect = NormalizeAnswer(question.CorrectAnswer);

        if (question.QuestionType == QuestionType.TrueFalse)
        {
            var isMatch = NormalizeBoolean(normalizedStudent) == NormalizeBoolean(normalizedCorrect)
                          && NormalizeBoolean(normalizedStudent) is not null;
            return new QuestionGradingOutcome(isMatch, isMatch ? question.Points : 0m);
        }

        var exactMatch = string.Equals(normalizedStudent, normalizedCorrect, StringComparison.OrdinalIgnoreCase);
        return new QuestionGradingOutcome(exactMatch, exactMatch ? question.Points : 0m);
    }

    public BloomSummary CalculateBloomSummary(IEnumerable<Question> questions)
    {
        var list = questions.ToList();
        var total = list.Count;
        var allLevels = Enum.GetValues<BloomLevel>();
        var distribution = new List<BloomLevelStat>(allLevels.Length);

        foreach (var level in allLevels)
        {
            var count = list.Count(q => q.BloomLevel == level);
            var percentage = total > 0 ? Math.Round(count * 100.0 / total, 1) : 0;
            distribution.Add(new BloomLevelStat
            {
                BloomLevel = level.ToString(),
                Count = count,
                Percentage = percentage
            });
        }

        var higherOrderCount = list.Count(q =>
            q.BloomLevel is BloomLevel.Analyze or BloomLevel.Evaluate or BloomLevel.Create);

        return new BloomSummary
        {
            TotalQuestions = total,
            HigherOrderPercentage = total > 0 ? Math.Round(higherOrderCount * 100.0 / total, 1) : 0,
            Distribution = distribution
        };
    }

    public string SerializeBloomSummary(IEnumerable<Question> questions)
    {
        return JsonSerializer.Serialize(CalculateBloomSummary(questions), JsonOptions);
    }

    private static string NormalizeAnswer(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
    }

    private static bool? NormalizeBoolean(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "true" or "doğru" or "dogru" or "evet" => true,
            "false" or "yanlış" or "yanlis" or "hayır" or "hayir" => false,
            _ => null
        };
    }
}
