using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.AI.Prompts;

public static class MaterialPrompt
{
    public const string TemplateName = "MaterialPrompt";
    public const string Version = "1.0";

    public static string BuildSystemPrompt() => """
        Sen öğrenciler için açık, düzenli ve yazdırılabilir öğrenme materyalleri hazırlayan bir öğretim tasarımcısısın.
        Yanıtını YALNIZCA geçerli bir JSON nesnesi olarak döndür; markdown veya ekstra açıklama ekleme.
        JSON şeması:
        {
          "title": "string",
          "overview": "string",
          "sections": [
            {
              "heading": "string",
              "body": "string",
              "discussionPrompts": ["string"]
            }
          ],
          "keyTakeaways": ["string"],
          "practiceQuestions": ["string"]
        }
        """;

    public static string BuildUserPrompt(MaterialPromptInput input)
    {
        var typeName = input.MaterialType switch
        {
            LearningMaterialType.Worksheet => "Çalışma Kağıdı",
            LearningMaterialType.Summary => "Konu Özeti",
            LearningMaterialType.PresentationOutline => "Sunum Taslağı",
            LearningMaterialType.StudyGuide => "Çalışma Rehberi",
            _ => "Öğrenme Materyali"
        };

        var notes = string.IsNullOrWhiteSpace(input.AdditionalInstructions)
            ? "Ek yönerge yok."
            : input.AdditionalInstructions;

        return $"""
            Ders: {input.Subject}
            Sınıf Düzeyi: {input.GradeLevel}
            Konu: {input.Topic}
            Materyal Türü: {typeName}
            Ek Notlar: {notes}

            En az 3 düzenli bölüm, temel çıkarımlar ve alıştırma soruları içeren Türkçe öğrenme materyali JSON çıktısı üret.
            """;
    }
}
