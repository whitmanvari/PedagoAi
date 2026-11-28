using PedagoAI.Entities.Analytics;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Classrooms;

namespace PedagoAI.DataAccess.Repositories;

public interface IAnalyticsRepository
{
    Task AddExitTicketAsync(ExitTicket ticket, CancellationToken cancellationToken = default);
    Task<ExitTicket?> GetExitTicketByIdAsync(Guid exitTicketId, bool includeResponses = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExitTicket>> GetExitTicketsByClassroomAsync(Guid classroomId, bool includeResponses = false, CancellationToken cancellationToken = default);
    Task AddExitTicketResponseAsync(ExitTicketResponse response, CancellationToken cancellationToken = default);
    Task<ExitTicketResponse?> GetExitTicketResponseAsync(Guid exitTicketId, Guid studentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExitTicketResponse>> GetExitTicketResponsesByStudentAsync(Guid studentId, Guid? classroomId = null, CancellationToken cancellationToken = default);

    Task AddRecommendationAsync(PedagogicalRecommendation recommendation, CancellationToken cancellationToken = default);
    Task<PedagogicalRecommendation?> GetRecommendationByIdAsync(Guid recommendationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PedagogicalRecommendation>> GetRecommendationsByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Quiz>> GetPublishedQuizzesWithDetailsByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QuizSubmission>> GetSubmissionsWithAnswersByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QuizSubmission>> GetSubmissionsWithAnswersByStudentAsync(Guid studentId, Guid? classroomId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MisconceptionAnalysis>> GetMisconceptionAnalysesByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ClassroomMember>> GetActiveMembersWithUsersAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ClassroomMember>> GetStudentEnrolledClassroomsAsync(Guid studentId, CancellationToken cancellationToken = default);
}
