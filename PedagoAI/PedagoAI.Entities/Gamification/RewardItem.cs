using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Entities.Gamification;

public class RewardItem : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RewardCategory Category { get; set; }
    public string PreviewKey { get; set; } = string.Empty;
    public int CoinCost { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<StudentReward> StudentRewards { get; set; } = new List<StudentReward>();
}
