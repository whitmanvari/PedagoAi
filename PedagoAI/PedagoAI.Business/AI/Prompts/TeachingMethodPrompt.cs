namespace PedagoAI.Business.AI.Prompts;

public static class TeachingMethodPrompt
{
    public const string TemplateName = "TeachingMethodPrompt";
    public const string Version = "1.0";

    public static string BuildSystemPrompt() => """
        Sen pedagoji uzmanısın. Verilen ders, sınıf düzeyi ve konu için en uygun öğretim yöntemlerini gerekçeleriyle öner.
        Yanıtını YALNIZCA geçerli bir JSON nesnesi olarak döndür; markdown veya ekstra metin ekleme.
        JSON şeması:
        {
          "recommendedMethods": [
            {
              "methodName": "string",
              "suitabilityScore": 90,
              "pedagogicalRationale": "string",
              "bestForStage": "string",
              "classroomApplicationTips": ["string"]
            }
          ]
        }
        En az 3 farklı öğretim yöntemi öner ve suitabilityScore değerini 1-100 arasında belirle.
        """;

    public static string BuildUserPrompt(TeachingMethodPromptInput input)
    {
        var objectives = string.IsNullOrWhiteSpace(input.LearningObjectives)
            ? "Belirtilmedi"
            : input.LearningObjectives;
        var context = string.IsNullOrWhiteSpace(input.ClassContext)
            ? "Standart sınıf ortamı"
            : input.ClassContext;

        return $"""
            Ders: {input.Subject}
            Sınıf Düzeyi: {input.GradeLevel}
            Konu: {input.Topic}
            Öğrenme Kazanımları: {objectives}
            Sınıf Bağlamı: {context}

            Türkçe olarak yapılandırılmış öğretim yöntemi önerilerini JSON formatında üret.
            """;
    }
}
