using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PedagoAI.Entities.Analytics;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Gamification;
using PedagoAI.Entities.Governance;
using PedagoAI.Entities.Identity;
using PedagoAI.Entities.Socratic;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.DataAccess.Context;

public class PedagoDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public PedagoDbContext(DbContextOptions<PedagoDbContext> options) : base(options)
    {
    }

    public DbSet<AiGenerationLog> AiGenerationLogs => Set<AiGenerationLog>();
    public DbSet<AIRequestLog> AIRequestLogs => Set<AIRequestLog>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<ClassroomMember> ClassroomMembers => Set<ClassroomMember>();
    public DbSet<LessonPlan> LessonPlans => Set<LessonPlan>();
    public DbSet<LearningOutcome> LearningOutcomes => Set<LearningOutcome>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<LearningMaterial> LearningMaterials => Set<LearningMaterial>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuizSubmission> QuizSubmissions => Set<QuizSubmission>();
    public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();
    public DbSet<MisconceptionAnalysis> MisconceptionAnalyses => Set<MisconceptionAnalysis>();
    public DbSet<ExitTicket> ExitTickets => Set<ExitTicket>();
    public DbSet<ExitTicketResponse> ExitTicketResponses => Set<ExitTicketResponse>();
    public DbSet<PedagogicalRecommendation> PedagogicalRecommendations => Set<PedagogicalRecommendation>();
    public DbSet<SocraticSession> SocraticSessions => Set<SocraticSession>();
    public DbSet<SocraticMessage> SocraticMessages => Set<SocraticMessage>();
    public DbSet<StudentGamificationProfile> StudentGamificationProfiles => Set<StudentGamificationProfile>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<StudentBadge> StudentBadges => Set<StudentBadge>();
    public DbSet<Quest> Quests => Set<Quest>();
    public DbSet<StudentQuest> StudentQuests => Set<StudentQuest>();
    public DbSet<RewardItem> RewardItems => Set<RewardItem>();
    public DbSet<StudentReward> StudentRewards => Set<StudentReward>();
    public DbSet<XpTransaction> XpTransactions => Set<XpTransaction>();
    public DbSet<DuelChallenge> DuelChallenges => Set<DuelChallenge>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(PedagoDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
            }
        }

        foreach (var entry in ChangeTracker.Entries<ApplicationUser>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
