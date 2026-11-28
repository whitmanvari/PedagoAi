using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PedagoAI.Business.AI.Prompts;
using PedagoAI.Business.Options;
using PedagoAI.Business.Privacy;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Governance;

namespace PedagoAI.Business.AI;

public class OpenAiCompatibleService : IAIService, ILlmClient
{
    private const string DefaultGeminiOpenAiBaseUrl = "https://generativelanguage.googleapis.com/v1beta/openai/";
    private const string GeminiNativeModelsBaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/";
    private const string VertexExpressModelsBaseUrl = "https://aiplatform.googleapis.com/v1/publishers/google/models/";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _httpClient;
    private readonly AiOptions _options;
    private readonly IPiiSanitizerService _piiSanitizer;
    private readonly AIResponseValidator _validator;
    private readonly IGenericRepository<AIRequestLog> _logRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OpenAiCompatibleService> _logger;

    public OpenAiCompatibleService(
        HttpClient httpClient,
        IOptions<AiOptions> options,
        IPiiSanitizerService piiSanitizer,
        AIResponseValidator validator,
        IGenericRepository<AIRequestLog> logRepository,
        IUnitOfWork unitOfWork,
        ILogger<OpenAiCompatibleService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _piiSanitizer = piiSanitizer;
        _validator = validator;
        _logRepository = logRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public Task<AiExecutionResult<LessonPlanAiPayload>> GenerateLessonPlanAsync(
        Guid userId,
        LessonPlanPromptInput input,
        CancellationToken cancellationToken = default)
    {
        var sanitized = input with
        {
            Subject = _piiSanitizer.SanitizeText(input.Subject),
            GradeLevel = _piiSanitizer.SanitizeText(input.GradeLevel),
            Topic = _piiSanitizer.SanitizeText(input.Topic),
            TargetOutcomes = string.IsNullOrWhiteSpace(input.TargetOutcomes)
                ? null
                : _piiSanitizer.SanitizeText(input.TargetOutcomes)
        };

        return ExecuteFeatureAsync(
            userId,
            AiFeatureType.LessonPlan,
            LessonPlanPrompt.TemplateName,
            LessonPlanPrompt.Version,
            LessonPlanPrompt.BuildSystemPrompt(),
            LessonPlanPrompt.BuildUserPrompt(sanitized),
            raw => _validator.ValidateLessonPlan(raw, sanitized.InstructionalModel),
            () => BuildLessonPlanFallback(sanitized),
            cancellationToken);
    }

    public Task<AiExecutionResult<TeachingMethodsAiPayload>> RecommendTeachingMethodsAsync(
        Guid userId,
        TeachingMethodPromptInput input,
        CancellationToken cancellationToken = default)
    {
        var sanitized = input with
        {
            Subject = _piiSanitizer.SanitizeText(input.Subject),
            GradeLevel = _piiSanitizer.SanitizeText(input.GradeLevel),
            Topic = _piiSanitizer.SanitizeText(input.Topic),
            LearningObjectives = string.IsNullOrWhiteSpace(input.LearningObjectives)
                ? null
                : _piiSanitizer.SanitizeText(input.LearningObjectives),
            ClassContext = string.IsNullOrWhiteSpace(input.ClassContext)
                ? null
                : _piiSanitizer.SanitizeText(input.ClassContext)
        };

        return ExecuteFeatureAsync(
            userId,
            AiFeatureType.MethodRecommendation,
            TeachingMethodPrompt.TemplateName,
            TeachingMethodPrompt.Version,
            TeachingMethodPrompt.BuildSystemPrompt(),
            TeachingMethodPrompt.BuildUserPrompt(sanitized),
            raw => _validator.ValidateTeachingMethods(raw),
            () => BuildTeachingMethodsFallback(sanitized),
            cancellationToken);
    }

    public Task<AiExecutionResult<ActivityAiPayload>> GenerateActivityAsync(
        Guid userId,
        ActivityPromptInput input,
        CancellationToken cancellationToken = default)
    {
        var sanitized = input with
        {
            Subject = _piiSanitizer.SanitizeText(input.Subject),
            GradeLevel = _piiSanitizer.SanitizeText(input.GradeLevel),
            Topic = _piiSanitizer.SanitizeText(input.Topic),
            ActivityType = _piiSanitizer.SanitizeText(input.ActivityType),
            AdditionalInstructions = string.IsNullOrWhiteSpace(input.AdditionalInstructions)
                ? null
                : _piiSanitizer.SanitizeText(input.AdditionalInstructions)
        };

        return ExecuteFeatureAsync(
            userId,
            AiFeatureType.Activity,
            ActivityPrompt.TemplateName,
            ActivityPrompt.Version,
            ActivityPrompt.BuildSystemPrompt(),
            ActivityPrompt.BuildUserPrompt(sanitized),
            raw => _validator.ValidateActivity(raw),
            () => BuildActivityFallback(sanitized),
            cancellationToken);
    }

    public Task<AiExecutionResult<MaterialAiPayload>> GenerateMaterialAsync(
        Guid userId,
        MaterialPromptInput input,
        CancellationToken cancellationToken = default)
    {
        var sanitized = input with
        {
            Subject = _piiSanitizer.SanitizeText(input.Subject),
            GradeLevel = _piiSanitizer.SanitizeText(input.GradeLevel),
            Topic = _piiSanitizer.SanitizeText(input.Topic),
            AdditionalInstructions = string.IsNullOrWhiteSpace(input.AdditionalInstructions)
                ? null
                : _piiSanitizer.SanitizeText(input.AdditionalInstructions)
        };

        return ExecuteFeatureAsync(
            userId,
            AiFeatureType.Material,
            MaterialPrompt.TemplateName,
            MaterialPrompt.Version,
            MaterialPrompt.BuildSystemPrompt(),
            MaterialPrompt.BuildUserPrompt(sanitized),
            raw => _validator.ValidateMaterial(raw),
            () => BuildMaterialFallback(sanitized),
            cancellationToken);
    }

    public async Task<LlmRawResponse> GenerateStructuredAsync(
        LlmRequest request,
        CancellationToken cancellationToken = default)
    {
        var modelName = string.IsNullOrWhiteSpace(_options.Model) ? "gemini-3.8-flash" : _options.Model.Trim();
        var apiKey = _options.ApiKey.Trim();
        var configuredBaseUrl = string.IsNullOrWhiteSpace(_options.BaseUrl)
            ? DefaultGeminiOpenAiBaseUrl
            : _options.BaseUrl.Trim();

        var isGoogleAuthKey = apiKey.StartsWith("AQ.", StringComparison.Ordinal);
        var isGoogleEndpoint = configuredBaseUrl.Contains("googleapis.com", StringComparison.OrdinalIgnoreCase);

        if (isGoogleAuthKey || IsNativeGeminiUrl(configuredBaseUrl))
        {
            var primaryNativeUrl = BuildNativeGeminiUrl(configuredBaseUrl, modelName);
            var primaryResult = await SendGeminiNativeAsync(primaryNativeUrl, apiKey, modelName, request, cancellationToken);
            if (primaryResult.IsSuccess || !ShouldTryAlternateGeminiHost(primaryResult.ErrorCode))
            {
                return primaryResult;
            }

            var alternateUrl = primaryNativeUrl.Contains("aiplatform.googleapis.com", StringComparison.OrdinalIgnoreCase)
                ? $"{GeminiNativeModelsBaseUrl}{Uri.EscapeDataString(NormalizeModelId(modelName))}:generateContent"
                : $"{VertexExpressModelsBaseUrl}{Uri.EscapeDataString(NormalizeModelId(modelName))}:generateContent";

            _logger.LogInformation("Birincil Gemini uç noktası ({ErrorCode}) başarısız oldu; alternatif generateContent uç noktası deneniyor.", primaryResult.ErrorCode);
            var alternateResult = await SendGeminiNativeAsync(alternateUrl, apiKey, modelName, request, cancellationToken);
            if (alternateResult.IsSuccess)
            {
                return alternateResult;
            }

            var combinedDetail = $"{primaryResult.ErrorDetail} | Alternatif: {alternateResult.ErrorDetail}";
            return primaryResult with { ErrorDetail = SanitizeErrorDetail(combinedDetail, apiKey) };
        }

        var openAiUrl = BuildOpenAiCompletionsUrl(configuredBaseUrl);
        var openAiResult = await SendOpenAiCompatibleAsync(openAiUrl, apiKey, modelName, request, cancellationToken);

        if (!openAiResult.IsSuccess && isGoogleEndpoint && ShouldTryAlternateGeminiHost(openAiResult.ErrorCode))
        {
            var nativeUrl = $"{GeminiNativeModelsBaseUrl}{Uri.EscapeDataString(NormalizeModelId(modelName))}:generateContent";
            _logger.LogInformation("OpenAI-uyumlu Gemini uç noktası ({ErrorCode}) başarısız oldu; yerel generateContent uç noktası deneniyor.", openAiResult.ErrorCode);
            var nativeResult = await SendGeminiNativeAsync(nativeUrl, apiKey, modelName, request, cancellationToken);
            if (nativeResult.IsSuccess)
            {
                return nativeResult;
            }

            var combinedDetail = $"{openAiResult.ErrorDetail} | Native: {nativeResult.ErrorDetail}";
            return openAiResult with { ErrorDetail = SanitizeErrorDetail(combinedDetail, apiKey) };
        }

        return openAiResult;
    }

    private async Task<LlmRawResponse> SendOpenAiCompatibleAsync(
        string requestUrl,
        string apiKey,
        string modelName,
        LlmRequest request,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        using var timeoutCts = CreateTimeoutTokenSource(cancellationToken);

        var payload = new
        {
            model = modelName,
            temperature = 0.4,
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "system", content = request.SystemPrompt },
                new { role = "user", content = request.UserPrompt }
            }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUrl)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload, SerializerOptions), Encoding.UTF8, "application/json")
        };
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        try
        {
            using var response = await _httpClient.SendAsync(httpRequest, timeoutCts.Token);
            var body = await response.Content.ReadAsStringAsync(timeoutCts.Token);
            stopwatch.Stop();

            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;
                var detail = ExtractUpstreamError(body, statusCode, apiKey);
                _logger.LogWarning("AI sağlayıcı (OpenAI-compatible) hata döndü. Url: {Url}, Status: {StatusCode}, Detay: {Detail}", requestUrl, statusCode, detail);
                return new LlmRawResponse(false, string.Empty, modelName, 0, 0, (int)stopwatch.ElapsedMilliseconds, $"HTTP_{statusCode}", detail);
            }

            using var doc = JsonDocument.Parse(body);
            var messageElement = doc.RootElement.GetProperty("choices")[0].GetProperty("message");
            var content = ExtractOpenAiMessageContent(messageElement);

            var inputTokens = 0;
            var outputTokens = 0;
            if (doc.RootElement.TryGetProperty("usage", out var usage))
            {
                if (usage.TryGetProperty("prompt_tokens", out var p)) inputTokens = p.GetInt32();
                if (usage.TryGetProperty("completion_tokens", out var c)) outputTokens = c.GetInt32();
            }

            return new LlmRawResponse(true, content, modelName, inputTokens, outputTokens, (int)stopwatch.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            stopwatch.Stop();
            var detail = $"İstek {_options.TimeoutSeconds} sn zaman aşımına uğradı ({requestUrl}).";
            _logger.LogWarning("AI sağlayıcı zaman aşımı: {Detail}", detail);
            return new LlmRawResponse(false, string.Empty, modelName, 0, 0, (int)stopwatch.ElapsedMilliseconds, "AI_TIMEOUT", detail);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            var detail = SanitizeErrorDetail(ex.Message, apiKey);
            _logger.LogError(ex, "AI sağlayıcı isteği sırasında hata oluştu. Url: {Url}", requestUrl);
            return new LlmRawResponse(false, string.Empty, modelName, 0, 0, (int)stopwatch.ElapsedMilliseconds, "AI_PROVIDER_ERROR", detail);
        }
    }

    private async Task<LlmRawResponse> SendGeminiNativeAsync(
        string requestUrl,
        string apiKey,
        string modelName,
        LlmRequest request,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        using var timeoutCts = CreateTimeoutTokenSource(cancellationToken);

        var payload = new
        {
            systemInstruction = new
            {
                parts = new object[] { new { text = request.SystemPrompt } }
            },
            contents = new object[]
            {
                new
                {
                    role = "user",
                    parts = new object[] { new { text = request.UserPrompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.4,
                responseMimeType = "application/json"
            }
        };

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUrl)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload, SerializerOptions), Encoding.UTF8, "application/json")
        };
        httpRequest.Headers.TryAddWithoutValidation("x-goog-api-key", apiKey);

        try
        {
            using var response = await _httpClient.SendAsync(httpRequest, timeoutCts.Token);
            var body = await response.Content.ReadAsStringAsync(timeoutCts.Token);
            stopwatch.Stop();

            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;
                var detail = ExtractUpstreamError(body, statusCode, apiKey);
                _logger.LogWarning("AI sağlayıcı (Gemini generateContent) hata döndü. Url: {Url}, Status: {StatusCode}, Detay: {Detail}", requestUrl, statusCode, detail);
                return new LlmRawResponse(false, string.Empty, modelName, 0, 0, (int)stopwatch.ElapsedMilliseconds, $"HTTP_{statusCode}", detail);
            }

            using var doc = JsonDocument.Parse(body);
            var content = ExtractGeminiNativeContent(doc.RootElement);

            var inputTokens = 0;
            var outputTokens = 0;
            if (doc.RootElement.TryGetProperty("usageMetadata", out var usage))
            {
                if (usage.TryGetProperty("promptTokenCount", out var p)) inputTokens = p.GetInt32();
                if (usage.TryGetProperty("candidatesTokenCount", out var c)) outputTokens = c.GetInt32();
            }

            return new LlmRawResponse(true, content, modelName, inputTokens, outputTokens, (int)stopwatch.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            stopwatch.Stop();
            var detail = $"İstek {_options.TimeoutSeconds} sn zaman aşımına uğradı ({requestUrl}).";
            _logger.LogWarning("Gemini generateContent zaman aşımı: {Detail}", detail);
            return new LlmRawResponse(false, string.Empty, modelName, 0, 0, (int)stopwatch.ElapsedMilliseconds, "AI_TIMEOUT", detail);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            var detail = SanitizeErrorDetail(ex.Message, apiKey);
            _logger.LogError(ex, "Gemini generateContent isteği sırasında hata oluştu. Url: {Url}", requestUrl);
            return new LlmRawResponse(false, string.Empty, modelName, 0, 0, (int)stopwatch.ElapsedMilliseconds, "AI_PROVIDER_ERROR", detail);
        }
    }

    private CancellationTokenSource CreateTimeoutTokenSource(CancellationToken cancellationToken)
    {
        var timeoutSeconds = _options.TimeoutSeconds > 0 ? _options.TimeoutSeconds : 120;
        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
        return cts;
    }

    private static string BuildOpenAiCompletionsUrl(string configuredBaseUrl)
    {
        var trimmed = configuredBaseUrl.Trim().TrimEnd('/');
        if (trimmed.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }
        return $"{trimmed}/chat/completions";
    }

    private static bool IsNativeGeminiUrl(string baseUrl)
    {
        return baseUrl.Contains(":generateContent", StringComparison.OrdinalIgnoreCase)
               || baseUrl.Contains("aiplatform.googleapis.com", StringComparison.OrdinalIgnoreCase)
               || (baseUrl.Contains("generativelanguage.googleapis.com", StringComparison.OrdinalIgnoreCase)
                   && !baseUrl.Contains("/openai", StringComparison.OrdinalIgnoreCase));
    }

    private static string BuildNativeGeminiUrl(string configuredBaseUrl, string modelName)
    {
        var trimmed = configuredBaseUrl.Trim().TrimEnd('/');
        if (trimmed.Contains(":generateContent", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }

        var normalizedModel = Uri.EscapeDataString(NormalizeModelId(modelName));
        if (trimmed.Contains("aiplatform.googleapis.com", StringComparison.OrdinalIgnoreCase))
        {
            if (trimmed.EndsWith("/models", StringComparison.OrdinalIgnoreCase))
            {
                return $"{trimmed}/{normalizedModel}:generateContent";
            }
            return $"{VertexExpressModelsBaseUrl}{normalizedModel}:generateContent";
        }

        return $"{GeminiNativeModelsBaseUrl}{normalizedModel}:generateContent";
    }

    private static string NormalizeModelId(string modelName)
    {
        var clean = modelName.Trim();
        return clean.StartsWith("models/", StringComparison.OrdinalIgnoreCase)
            ? clean["models/".Length..]
            : clean;
    }

    private static bool ShouldTryAlternateGeminiHost(string? errorCode)
    {
        return errorCode is "HTTP_400" or "HTTP_401" or "HTTP_403" or "HTTP_404";
    }

    private static string ExtractOpenAiMessageContent(JsonElement messageElement)
    {
        if (!messageElement.TryGetProperty("content", out var contentElement))
        {
            return string.Empty;
        }

        if (contentElement.ValueKind == JsonValueKind.String)
        {
            return contentElement.GetString() ?? string.Empty;
        }

        if (contentElement.ValueKind == JsonValueKind.Array)
        {
            var sb = new StringBuilder();
            foreach (var part in contentElement.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var textEl) && textEl.ValueKind == JsonValueKind.String)
                {
                    sb.Append(textEl.GetString());
                }
            }
            return sb.ToString();
        }

        return string.Empty;
    }

    private static string ExtractGeminiNativeContent(JsonElement root)
    {
        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
        {
            return string.Empty;
        }

        var firstCandidate = candidates[0];
        if (!firstCandidate.TryGetProperty("content", out var content)
            || !content.TryGetProperty("parts", out var parts))
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("thought", out var isThought) && isThought.ValueKind == JsonValueKind.True)
            {
                continue;
            }

            if (part.TryGetProperty("text", out var textEl) && textEl.ValueKind == JsonValueKind.String)
            {
                sb.Append(textEl.GetString());
            }
        }

        return sb.ToString();
    }

    private static string ExtractUpstreamError(string body, int statusCode, string apiKey)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return $"HTTP {statusCode} (boş hata yanıtı)";
        }

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
            {
                root = root[0];
            }

            if (root.TryGetProperty("error", out var errorObj))
            {
                var status = errorObj.TryGetProperty("status", out var s) ? s.GetString() : null;
                var message = errorObj.TryGetProperty("message", out var m) ? m.GetString() : null;
                var combined = string.IsNullOrWhiteSpace(status)
                    ? $"HTTP {statusCode}: {message}"
                    : $"HTTP {statusCode} ({status}): {message}";
                return SanitizeErrorDetail(combined, apiKey);
            }
        }
        catch (JsonException)
        {
        }

        return SanitizeErrorDetail($"HTTP {statusCode}: {body}", apiKey);
    }

    private static string SanitizeErrorDetail(string raw, string apiKey)
    {
        var clean = raw.Replace('\r', ' ').Replace('\n', ' ').Trim();
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            clean = clean.Replace(apiKey, "[REDACTED]", StringComparison.Ordinal);
        }
        return clean.Length > 280 ? clean[..280] : clean;
    }

    private async Task<AiExecutionResult<T>> ExecuteFeatureAsync<T>(
        Guid userId,
        AiFeatureType featureType,
        string templateName,
        string templateVersion,
        string systemPrompt,
        string userPrompt,
        Func<string, AiValidationResult<T>> validator,
        Func<T> fallbackFactory,
        CancellationToken cancellationToken)
    {
        var modelName = string.IsNullOrWhiteSpace(_options.Model) ? "gemini-3.8-flash" : _options.Model;
        var provider = string.IsNullOrWhiteSpace(_options.Provider) ? "GeminiOpenAICompatible" : _options.Provider;

        if (!HasConfiguredApiKey())
        {
            var fallbackPayload = fallbackFactory();
            await SaveLogAsync(
                userId,
                featureType,
                templateName,
                templateVersion,
                provider,
                $"{modelName} (fallback)",
                0,
                0,
                5,
                true,
                true,
                null,
                null,
                cancellationToken);

            return new AiExecutionResult<T>(true, fallbackPayload, true, $"{modelName} (fallback)");
        }

        var currentPrompt = userPrompt;
        LlmRawResponse? lastRaw = null;
        string? lastValidationError = null;

        for (var attempt = 0; attempt < 2; attempt++)
        {
            var llmRequest = new LlmRequest(featureType, $"{templateName}@{templateVersion}", systemPrompt, currentPrompt, templateName);
            lastRaw = await GenerateStructuredAsync(llmRequest, cancellationToken);

            if (!lastRaw.IsSuccess)
            {
                var summary = lastRaw.ErrorDetail ?? "Sağlayıcı yanıt vermedi veya zaman aşımına uğradı.";
                await SaveLogAsync(
                    userId,
                    featureType,
                    templateName,
                    templateVersion,
                    provider,
                    lastRaw.ModelName,
                    lastRaw.InputTokens,
                    lastRaw.OutputTokens,
                    lastRaw.LatencyMs,
                    false,
                    false,
                    lastRaw.ErrorCode,
                    summary,
                    cancellationToken);

                var clientMessage = _options.IncludeDetailedErrors && !string.IsNullOrWhiteSpace(lastRaw.ErrorDetail)
                    ? $"Yapay zeka servisinden yanıt alınamadı. ({lastRaw.ErrorDetail})"
                    : "Yapay zeka servisinden yanıt alınamadı. Lütfen daha sonra tekrar deneyin.";

                return new AiExecutionResult<T>(
                    false,
                    default,
                    false,
                    lastRaw.ModelName,
                    lastRaw.ErrorCode ?? "AI_PROVIDER_ERROR",
                    clientMessage);
            }

            var validation = validator(lastRaw.RawJson);
            if (validation.IsValid && validation.Data is not null)
            {
                await SaveLogAsync(
                    userId,
                    featureType,
                    templateName,
                    templateVersion,
                    provider,
                    lastRaw.ModelName,
                    lastRaw.InputTokens,
                    lastRaw.OutputTokens,
                    lastRaw.LatencyMs,
                    true,
                    false,
                    null,
                    null,
                    cancellationToken);

                return new AiExecutionResult<T>(true, validation.Data, false, lastRaw.ModelName);
            }

            lastValidationError = validation.ErrorReason;
            _logger.LogWarning("AI yanıtı şema doğrulamasından geçemedi (deneme {Attempt}): {Reason}", attempt + 1, lastValidationError);
            currentPrompt = $"{userPrompt}\n\nÖnceki çıktı şemaya uymadı ({lastValidationError}). Yalnızca istenen geçerli JSON nesnesini döndür.";
        }

        await SaveLogAsync(
            userId,
            featureType,
            templateName,
            templateVersion,
            provider,
            lastRaw?.ModelName ?? modelName,
            lastRaw?.InputTokens ?? 0,
            lastRaw?.OutputTokens ?? 0,
            lastRaw?.LatencyMs ?? 0,
            false,
            false,
            "AI_INVALID_OUTPUT",
            lastValidationError,
            cancellationToken);

        var invalidMessage = _options.IncludeDetailedErrors && !string.IsNullOrWhiteSpace(lastValidationError)
            ? $"Yapay zeka çıktısı beklenen yapıya uymadı. ({lastValidationError})"
            : "Yapay zeka çıktısı beklenen yapıya uymadı. Lütfen isteği tekrar deneyin.";

        return new AiExecutionResult<T>(
            false,
            default,
            false,
            lastRaw?.ModelName ?? modelName,
            "AI_INVALID_OUTPUT",
            invalidMessage);
    }

    private bool HasConfiguredApiKey()
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey)) return false;
        var key = _options.ApiKey.Trim();
        return !key.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase)
               && !key.StartsWith("DEV_ONLY", StringComparison.OrdinalIgnoreCase);
    }

    private async Task SaveLogAsync(
        Guid userId,
        AiFeatureType featureType,
        string templateName,
        string templateVersion,
        string provider,
        string modelName,
        int inputTokens,
        int outputTokens,
        int latencyMs,
        bool isSuccess,
        bool isFallback,
        string? errorCode,
        string? errorSummary,
        CancellationToken cancellationToken)
    {
        try
        {
            var log = new AIRequestLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                FeatureType = featureType,
                PromptTemplateName = templateName,
                PromptTemplateVersion = templateVersion,
                Provider = provider,
                ModelName = modelName,
                InputTokens = inputTokens,
                OutputTokens = outputTokens,
                LatencyMs = latencyMs,
                IsSuccess = isSuccess,
                IsFallback = isFallback,
                ErrorCode = errorCode,
                ErrorSummary = errorSummary is { Length: > 300 } ? errorSummary[..300] : errorSummary
            };

            await _logRepository.AddAsync(log, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "AIRequestLog kaydı yazılamadı.");
        }
    }

    private static LessonPlanAiPayload BuildLessonPlanFallback(LessonPlanPromptInput input)
    {
        var phases = input.InstructionalModel switch
        {
            InstructionalModel.FiveE => new List<LessonPlanPhasePayload>
            {
                new()
                {
                    PhaseName = "1. Girme (Engage)",
                    DurationMinutes = Math.Max(5, input.DurationMinutes / 8),
                    TeacherActions = [$"'{input.Topic}' ile ilgili günlük hayattan merak uyandıran bir soru yöneltir."],
                    StudentActions = ["Ön bilgilerini paylaşır ve ilk tahminlerini söyler."],
                    MaterialsNeeded = ["Akıllı tahta", "Kısa görsel / problem kartı"]
                },
                new()
                {
                    PhaseName = "2. Keşfetme (Explore)",
                    DurationMinutes = Math.Max(10, input.DurationMinutes / 4),
                    TeacherActions = ["Küçük gruplara rehberli keşif görevleri dağıtır ve gözlem yapar."],
                    StudentActions = ["Grup arkadaşlarıyla örnekleri inceleyip örüntüleri not eder."],
                    MaterialsNeeded = ["Çalışma kağıdı", "Grup çalışma kartları"]
                },
                new()
                {
                    PhaseName = "3. Açıklama (Explain)",
                    DurationMinutes = Math.Max(10, input.DurationMinutes / 4),
                    TeacherActions = ["Öğrenci bulgularını toparlar, temel kavramları ve terminolojiyi netleştirir."],
                    StudentActions = ["Keşfettiklerini kendi cümleleriyle açıklar ve kavram haritasına ekler."],
                    MaterialsNeeded = ["Kavram özet slaytı"]
                },
                new()
                {
                    PhaseName = "4. Derinleştirme (Elaborate)",
                    DurationMinutes = Math.Max(8, input.DurationMinutes / 5),
                    TeacherActions = ["Yeni bir uygulama senaryosu sunar ve transfer soruları yöneltir."],
                    StudentActions = ["Edindiği kavramı farklı bir problem üzerinde uygular."],
                    MaterialsNeeded = ["Uygulama problem seti"]
                },
                new()
                {
                    PhaseName = "5. Değerlendirme (Evaluate)",
                    DurationMinutes = Math.Max(5, input.DurationMinutes - (Math.Max(5, input.DurationMinutes / 8) + Math.Max(10, input.DurationMinutes / 4) * 2 + Math.Max(8, input.DurationMinutes / 5))),
                    TeacherActions = ["Kısa çıkış kontrol soruları ile öğrenme düzeyini gözden geçirir."],
                    StudentActions = ["Kendi öğrenmesini özetler ve değerlendirme sorularını yanıtlar."],
                    MaterialsNeeded = ["Değerlendirme kontrol listesi"]
                }
            },
            _ => new List<LessonPlanPhasePayload>
            {
                new()
                {
                    PhaseName = "1. Giriş ve Hedef Paylaşımı",
                    DurationMinutes = Math.Max(5, input.DurationMinutes / 5),
                    TeacherActions = [$"'{input.Topic}' dersinin hedeflerini paylaşır ve ön bilgileri yoklar."],
                    StudentActions = ["Hedefleri dinler ve konuyla ilgili çağrışımlarını paylaşır."],
                    MaterialsNeeded = ["Tahta", "Konu giriş sunumu"]
                },
                new()
                {
                    PhaseName = "2. Ana Öğretim ve Uygulama",
                    DurationMinutes = Math.Max(15, (int)(input.DurationMinutes * 0.55)),
                    TeacherActions = ["Seçilen öğretim modeline göre kavramı örneklerle işler ve rehberlik eder."],
                    StudentActions = ["Bireysel veya grup halinde uygulama görevlerini tamamlar."],
                    MaterialsNeeded = ["Çalışma kağıdı", "Örnek problem kartları"]
                },
                new()
                {
                    PhaseName = "3. Pekiştirme ve Değerlendirme",
                    DurationMinutes = Math.Max(5, input.DurationMinutes - Math.Max(5, input.DurationMinutes / 5) - Math.Max(15, (int)(input.DurationMinutes * 0.55))),
                    TeacherActions = ["Sınıf tartışmasıyla temel noktaları özetler ve anlama kontrolü yapar."],
                    StudentActions = ["Öğrendiklerini özetler ve kısa kontrol sorularını yanıtlar."],
                    MaterialsNeeded = ["Kontrol soruları"]
                }
            }
        };

        return new LessonPlanAiPayload
        {
            Title = $"{input.GradeLevel} {input.Subject} — {input.Topic} Ders Planı",
            Summary = $"{input.Topic} konusunun {input.GradeLevel} düzeyinde aktif öğrenci katılımıyla kavranması için hazırlanmış örnek taslak.",
            LearningOutcomes =
            [
                $"{input.Topic} konusunun temel kavramlarını kendi cümleleriyle açıklayabilir.",
                $"{input.Topic} ile ilgili örnek durumları analiz edip çözüm üretebilir.",
                "Grup veya bireysel çalışmalarda elde ettiği bulguları kanıtlarıyla paylaşabilir."
            ],
            Phases = phases,
            AssessmentStrategy = "Süreç içi gözlem, kısa açık uçlu anlama kontrol soruları ve ders sonu öz değerlendirme.",
            DifferentiationNotes = "Destek ihtiyacı olan öğrenciler için yapılandırılmış ipucu kartları; ileri düzey öğrenciler için ek analiz soruları sunulur."
        };
    }

    private static TeachingMethodsAiPayload BuildTeachingMethodsFallback(TeachingMethodPromptInput input)
    {
        return new TeachingMethodsAiPayload
        {
            RecommendedMethods =
            [
                new TeachingMethodItemPayload
                {
                    MethodName = "5E Öğretim Modeli",
                    SuitabilityScore = 94,
                    PedagogicalRationale = $"{input.Topic} konusunun {input.GradeLevel} düzeyinde önce keşfedilip ardından yapılandırılmasını destekler.",
                    BestForStage = "Yeni kavram tanıtımı ve derinleştirme",
                    ClassroomApplicationTips =
                    [
                        "Derse günlük hayattan kısa bir çelişkili soru ile başlayın.",
                        "Keşfetme aşamasında öğrencilere ipucu kartları sunun."
                    ]
                },
                new TeachingMethodItemPayload
                {
                    MethodName = "İşbirlikli Öğrenme (Düşün-Eşleş-Paylaş)",
                    SuitabilityScore = 88,
                    PedagogicalRationale = "Akran etkileşimi sayesinde kavram yanılgılarının erken fark edilmesine yardımcı olur.",
                    BestForStage = "Pekiştirme ve tartışma aşaması",
                    ClassroomApplicationTips =
                    [
                        "Her öğrenciye önce 2 dakika bireysel düşünme süresi tanıyın.",
                        "Çiftlerin ortak yanıtını sınıfla paylaşmasını isteyin."
                    ]
                },
                new TeachingMethodItemPayload
                {
                    MethodName = "Sorgulama Temelli Öğrenme",
                    SuitabilityScore = 84,
                    PedagogicalRationale = $"{input.Subject} dersinde üst düzey düşünme ve kanıta dayalı akıl yürütme becerilerini geliştirir.",
                    BestForStage = "Uygulama ve analiz aşaması",
                    ClassroomApplicationTips =
                    [
                        "Açık uçlu bir araştırma sorusuyla süreci başlatın.",
                        "Öğrencilerden çıkarımlarını örneklerle gerekçelendirmelerini isteyin."
                    ]
                }
            ]
        };
    }

    private static ActivityAiPayload BuildActivityFallback(ActivityPromptInput input)
    {
        return new ActivityAiPayload
        {
            Title = $"{input.Topic} — {input.ActivityType} Etkinliği",
            ActivityType = input.ActivityType,
            Objective = $"Öğrencilerin {input.Topic} konusundaki temel ilkeleri aktif uygulama ile pekiştirmesi.",
            DurationMinutes = input.DurationMinutes,
            GroupStructure = "3-4 kişilik küçük çalışma grupları",
            Instructions =
            [
                $"Gruplara {input.Topic} ile ilgili vaka/örnek kartları dağıtılır.",
                "Her grup 10 dakika içinde temel kavramları belirleyip çözüm önerisini hazırlar.",
                "Grup sözcüleri elde ettikleri bulguları 2 dakikalık kısa sunumla sınıfa aktarır.",
                "Öğretmen ortak hataları ve güçlü çıkarımları tahtada özetler."
            ],
            MaterialsNeeded = ["Görev kartları", "Büyük kağıt veya dijital tahta", "Renkli kalemler"],
            AssessmentCheck = "Her grubun en az iki geçerli gerekçe sunması ve sınıf tartışmasına katılımı kontrol edilir."
        };
    }

    private static MaterialAiPayload BuildMaterialFallback(MaterialPromptInput input)
    {
        return new MaterialAiPayload
        {
            Title = $"{input.GradeLevel} {input.Subject} — {input.Topic} Öğrenme Materyali",
            Overview = $"Bu materyal {input.Topic} konusunun temel kavramlarını, örnek uygulamalarını ve pekiştirme sorularını sistematik biçimde sunar.",
            Sections =
            [
                new MaterialSectionPayload
                {
                    Heading = "1. Temel Kavramlar ve Tanımlar",
                    Body = $"{input.Topic} konusunu kavrayabilmek için önce temel bileşenler arasındaki ilişkileri netleştirmek gerekir. Kavramların günlük yaşamdaki karşılıkları öğrenmenin kalıcılığını artırır.",
                    DiscussionPrompts = [$"{input.Topic} konusunu günlük yaşamda hangi durumlarda gözlemliyoruz?"]
                },
                new MaterialSectionPayload
                {
                    Heading = "2. Örnek Uygulama ve Çözüm Adımları",
                    Body = "Bir problemi çözerken önce verilenleri ve istenenleri belirleyin, ardından uygun ilkeyi seçerek sonucu adım adım doğrulayın.",
                    DiscussionPrompts = ["Farklı bir çözüm yolu izleseydik sonuç nasıl etkilenirdi?"]
                },
                new MaterialSectionPayload
                {
                    Heading = "3. Sık Yapılan Hatalar ve Dikkat Edilecek Noktalar",
                    Body = "Kavramlar arasındaki neden-sonuç ilişkisi karıştırılmamalı, her adım kısa bir kontrolle doğrulanmalıdır.",
                    DiscussionPrompts = ["Bu konuda en çok hangi noktada zorlanıyorsunuz?"]
                }
            ],
            KeyTakeaways =
            [
                $"{input.Topic} konusunun temel ilkeleri sistematik olarak ilişkilendirilebilir.",
                "Örnek uygulamalar üzerinden kontrol yapmak kavram yanılgılarını azaltır."
            ],
            PracticeQuestions =
            [
                $"{input.Topic} kavramını kendi cümlelerinizle bir örnek vererek açıklayınız.",
                "Konunun temel aşamalarını sırasıyla yazınız ve her birinin önemini belirtiniz.",
                "Günlük hayattan bu konuya uyan özgün bir senaryo oluşturunuz."
            ]
        };
    }
}
