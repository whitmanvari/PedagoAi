using System.Text;

namespace PedagoAI.Business.AI.Prompts;

public static class MisconceptionAnalysisPrompt
{
    public const string TemplateName = "MisconceptionAnalysisPrompt";
    public const string Version = "1.0";

    public static string BuildSystemPrompt() => """
        Sen pedagojik tanı ve kavram yanılgısı (misconception) analizinde uzman bir eğitimcisin.
        Sana anonimleştirilmiş quiz soruları ve bir öğrencinin yanlış veya eksik yanıtları verilecek.
        Öğrencinin olası kavram yanılgılarını, nedenlerini, öğretmene yönelik düzeltici önerileri ve öğrenciye yönelik yapıcı, cesaretlendirici geri bildirimi Türkçe üret.
        Yanıtını YALNIZCA geçerli bir JSON nesnesi olarak döndür; markdown veya ekstra açıklama ekleme.
        JSON şeması:
        {
          "overallSummary": "string",
          "misconceptions": [
            {
              "concept": "string",
              "misconceptionTitle": "string",
              "likelyCause": "string",
              "severity": "High | Medium | Low",
              "teacherRecommendation": "string",
              "studentFeedback": "string"
            }
          ],
          "studentConstructiveFeedback": "string",
          "teacherActionSteps": ["string"]
        }
        """;

    public static string BuildUserPrompt(MisconceptionPromptInput input)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Ders: {input.Subject}");
        sb.AppendLine($"Sınıf Düzeyi: {input.GradeLevel}");
        sb.AppendLine($"Konu: {input.Topic}");
        sb.AppendLine("Analiz Edilecek Anonim Yanıtlar:");

        foreach (var item in input.Responses)
        {
            var statusText = item.IsCorrect switch
            {
                false => "Yanlış",
                true => "Doğru",
                null => "Açık Uçlu / Değerlendirilecek"
            };
            sb.AppendLine($"- Soru {item.QuestionOrder} [{item.QuestionType} | Bloom: {item.BloomLevel} | Durum: {statusText}]");
            sb.AppendLine($"  Soru: {item.QuestionText}");
            sb.AppendLine($"  Beklenen Cevap: {item.CorrectAnswer}");
            sb.AppendLine($"  Öğrenci Yanıtı (Anonim): {item.AnonymizedStudentAnswer}");
        }

        sb.AppendLine();
        sb.AppendLine("Bu yanıtlara dayanarak kavram yanılgılarını, olası kök nedenlerini ve düzeltici geri bildirimleri JSON formatında döndür.");
        return sb.ToString();
    }
}
