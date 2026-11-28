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
}
