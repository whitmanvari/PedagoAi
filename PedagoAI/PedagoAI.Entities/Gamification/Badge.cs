using PedagoAI.Entities.Common;

namespace PedagoAI.Entities.Gamification;

public class Badge : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconKey { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int XpBonus { get; set; }
    public int CoinBonus { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<StudentBadge> StudentBadges { get; set; } = new List<StudentBadge>();
}
