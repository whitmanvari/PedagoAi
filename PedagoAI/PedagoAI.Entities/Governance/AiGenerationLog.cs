using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Governance;

public class AiGenerationLog : BaseEntity
{
    public Guid UserId { get; set; }
    public AiFeatureType FeatureType { get; set; }
    public string PromptTemplateVersion { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int LatencyMs { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorCode { get; set; }

    public ApplicationUser? User { get; set; }
}
