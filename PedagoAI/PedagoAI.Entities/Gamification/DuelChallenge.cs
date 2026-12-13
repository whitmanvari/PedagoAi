using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Gamification;

public class DuelChallenge : BaseEntity
{
    public Guid ClassroomId { get; set; }
    public Guid ChallengerId { get; set; }
    public Guid OpponentId { get; set; }
    public string TopicTitle { get; set; } = string.Empty;
    public string QuestionsJson { get; set; } = "[]";
    public int ChallengerScore { get; set; }
    public int ChallengerTimeSeconds { get; set; }
    public int? OpponentScore { get; set; }
    public int? OpponentTimeSeconds { get; set; }
    public Guid? WinnerId { get; set; }
    public int StakeXp { get; set; } = 40;
    public DuelStatus Status { get; set; } = DuelStatus.Pending;
    public DateTime? CompletedAt { get; set; }

    public Classroom? Classroom { get; set; }
    public ApplicationUser? Challenger { get; set; }
    public ApplicationUser? Opponent { get; set; }
    public ApplicationUser? Winner { get; set; }
}
