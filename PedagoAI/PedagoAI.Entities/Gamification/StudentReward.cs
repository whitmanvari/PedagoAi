using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Gamification;

public class StudentReward : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid RewardItemId { get; set; }
    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
    public bool IsEquipped { get; set; }

    public ApplicationUser? Student { get; set; }
    public RewardItem? RewardItem { get; set; }
}
