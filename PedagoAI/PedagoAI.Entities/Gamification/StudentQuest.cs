using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Gamification;

public class StudentQuest : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid QuestId { get; set; }
    public string PeriodKey { get; set; } = string.Empty;
    public int TargetCount { get; set; }
    public int CurrentCount { get; set; }
    public int XpReward { get; set; }
    public int CoinReward { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsClaimed { get; set; }
    public DateTime? ClaimedAt { get; set; }

    public ApplicationUser? Student { get; set; }
    public Quest? Quest { get; set; }
}
