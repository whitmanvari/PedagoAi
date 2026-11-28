namespace PedagoAI.Business.AI;

public interface IAIService
{
    Task<AiExecutionResult<LessonPlanAiPayload>> GenerateLessonPlanAsync(
        Guid userId,
        LessonPlanPromptInput input,
        CancellationToken cancellationToken = default);

    Task<AiExecutionResult<TeachingMethodsAiPayload>> RecommendTeachingMethodsAsync(
        Guid userId,
        TeachingMethodPromptInput input,
        CancellationToken cancellationToken = default);

    Task<AiExecutionResult<ActivityAiPayload>> GenerateActivityAsync(
        Guid userId,
        ActivityPromptInput input,
        CancellationToken cancellationToken = default);

    Task<AiExecutionResult<MaterialAiPayload>> GenerateMaterialAsync(
        Guid userId,
        MaterialPromptInput input,
        CancellationToken cancellationToken = default);

    Task<AiExecutionResult<QuizAiPayload>> GenerateQuizAsync(
        Guid userId,
        QuizPromptInput input,
        CancellationToken cancellationToken = default);

    Task<AiExecutionResult<MisconceptionAnalysisAiPayload>> AnalyzeMisconceptionsAsync(
        Guid userId,
        MisconceptionPromptInput input,
        CancellationToken cancellationToken = default);

    Task<AiExecutionResult<PedagogicalRecommendationAiPayload>> GeneratePedagogicalRecommendationsAsync(
        Guid userId,
        PedagogicalRecommendationPromptInput input,
        CancellationToken cancellationToken = default);

    Task<AiExecutionResult<SocraticReplyAiPayload>> GenerateSocraticReplyAsync(
        Guid userId,
        SocraticPromptInput input,
        CancellationToken cancellationToken = default);
}
