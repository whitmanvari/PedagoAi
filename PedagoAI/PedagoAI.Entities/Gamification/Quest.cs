using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Entities.Gamification;

public class Quest : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public QuestPeriod Period { get; set; }
    public QuestTriggerType TriggerType { get; set; }
    public int TargetCount { get; set; }
    public int XpReward { get; set; }
    public int CoinReward { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<StudentQuest> StudentQuests { get; set; } = new List<StudentQuest>();
}
