using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.AI;

public record LlmRequest(
    AiFeatureType FeatureType,
    string PromptTemplateVersion,
    string SystemPrompt,
    string UserPrompt,
    string JsonSchemaName);

public record LlmRawResponse(
    bool IsSuccess,
    string RawJson,
    string ModelName,
    int InputTokens,
    int OutputTokens,
    int LatencyMs,
    string? ErrorCode = null,
    string? ErrorDetail = null);

public interface ILlmClient
{
    Task<LlmRawResponse> GenerateStructuredAsync(LlmRequest request, CancellationToken cancellationToken = default);
}
