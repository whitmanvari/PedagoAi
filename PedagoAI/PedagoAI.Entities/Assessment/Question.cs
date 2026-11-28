using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Entities.Assessment;

public class Question : BaseEntity
{
    public Guid QuizId { get; set; }
    public int OrderIndex { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionType QuestionType { get; set; }
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
    public BloomLevel BloomLevel { get; set; } = BloomLevel.Understand;
    public string? OptionsJson { get; set; }
    public string CorrectAnswer { get; set; } = string.Empty;
    public decimal Points { get; set; } = 10;
    public string? Explanation { get; set; }

    public Quiz? Quiz { get; set; }
}
