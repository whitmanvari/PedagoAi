using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Gamification;

public class StudentGamificationProfile : BaseEntity
{
    public Guid StudentId { get; set; }
    public int TotalXp { get; set; }
    public int Coins { get; set; }
    public int Level { get; set; } = 1;
    public string Title { get; set; } = "Meraklı Kaşif";
    public GamificationLeague League { get; set; } = GamificationLeague.Kasif;
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public DateTime? LastActivityDate { get; set; }
    public string? LearningGoal { get; set; }
    public string? StudyStyle { get; set; }
    public string SelectedMascotTheme { get; set; } = "default";
    public bool HasCompletedOnboarding { get; set; }

    public ApplicationUser? Student { get; set; }
}
