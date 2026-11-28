using System.Text;

namespace PedagoAI.Business.AI.Prompts;

public static class PedagogicalRecommendationPrompt
{
    public const string TemplateName = "analytics.recommendations";
    public const string Version = "v1.0";

    public static string BuildSystemPrompt()
    {
        return """
               Sen deneyimli bir öğretim tasarımı ve öğrenme analitiği uzmanısın.
               Görevin, yalnızca sana verilen gerçek ve anonimleştirilmiş sınıf metriklerine dayanarak öğretmene sonraki dersler için somut, uygulanabilir pedagojik iyileştirme önerileri sunmaktır.

               KESİN KURALLAR:
               1. Yalnızca geçerli JSON nesnesi döndür; markdown kod bloğu veya JSON dışı metin ekleme.
               2. Tüm açıklamalar doğal, akıcı ve akademik Türkçe olmalıdır.
               3. Girdi verisinde olmayan hiçbir sayısal metrik, öğrenci bilgisi veya ölçüm uydurma.
               4. Öğrenci adı, e-posta veya kişisel bilgiye asla atıfta bulunma; yalnızca anonim sınıf metrikleri üzerinden analiz yap.
               5. Her öneri için "priority" alanı yalnızca "High", "Medium" veya "Low" olmalıdır.
               6. Her öneri için "recommendedInstructionalModel" alanı şu 5 değerden biri olmalıdır:
                  "FiveE", "DirectInstruction", "InquiryBased", "ProjectBasedLearning", "CooperativeLearning".
               7. En az 2, en fazla 4 somut öneri üret.

               Beklenen JSON şeması:
               {
                 "overallAssessment": "string (sınıfın genel pedagojik durumunu gerçek metriklerle özetleyen 2-3 cümle)",
                 "recommendations": [
                   {
                     "priority": "High|Medium|Low",
                     "targetArea": "string (hedef konu, Bloom düzeyi veya kavram yanılgısı alanı)",
                     "evidenceFromMetrics": "string (yalnızca girdideki gerçek verilere dayanan kanıt)",
                     "suggestedAction": "string (sonraki derste uygulanabilecek somut öğretim eylemi)",
                     "recommendedInstructionalModel": "FiveE|DirectInstruction|InquiryBased|ProjectBasedLearning|CooperativeLearning"
                   }
                 ]
               }
               """;
    }

    public static string BuildUserPrompt(PedagogicalRecommendationPromptInput input)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Ders: {input.Subject}");
        sb.AppendLine($"Sınıf Düzeyi: {input.GradeLevel}");
        sb.AppendLine($"Aktif Öğrenci Sayısı: {input.ActiveStudentCount}");
        sb.AppendLine($"Yayınlanmış Quiz Sayısı: {input.PublishedQuizCount}");
        sb.AppendLine($"Toplam Quiz Gönderimi: {input.TotalSubmissionsCount}");
        sb.AppendLine($"Ortalama Quiz Başarısı: %{input.AverageQuizScorePercentage:0.#}");
        sb.AppendLine($"Quiz Tamamlama Oranı: %{input.CompletionRatePercentage:0.#}");
        sb.AppendLine($"Exit Ticket Yanıt Sayısı: {input.ExitTicketResponseCount}");
        sb.AppendLine($"Exit Ticket Ortalama Güven Düzeyi (1-5): {input.AverageExitTicketConfidence:0.##}");
        sb.AppendLine();

        sb.AppendLine("Bloom Taksonomisi Başarı Dağılımı:");
        foreach (var bloom in input.BloomMetrics)
        {
            sb.AppendLine($"- {bloom.BloomLevel}: %{bloom.AverageAccuracyPercentage:0.#} doğruluk ({bloom.AnsweredCount} yanıt, {bloom.QuestionCount} soru)");
        }

        sb.AppendLine();
        if (input.TopMisconceptions.Count > 0)
        {
            sb.AppendLine("Tespit Edilen Başlıca Kavram Yanılgıları:");
            foreach (var m in input.TopMisconceptions)
            {
                sb.AppendLine($"- {m.MisconceptionTitle} (Kavram: {m.Concept}, Önem: {m.Severity}, Sıklık: {m.AffectedCount})");
            }
        }
        else
        {
            sb.AppendLine("Tespit Edilen Kavram Yanılgısı: Henüz kayıtlı kavram yanılgısı analizi yok.");
        }

        if (input.AnonymizedExitTicketThemes.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("Anonimleştirilmiş Exit Ticket Öne Çıkan Yanıtlar:");
            foreach (var snippet in input.AnonymizedExitTicketThemes)
            {
                sb.AppendLine($"- {snippet}");
            }
        }

        sb.AppendLine();
        sb.AppendLine("Bu gerçek sınıf metriklerine göre sonraki dersler için önceliklendirilmiş pedagojik iyileştirme önerilerini JSON olarak üret.");
        return sb.ToString();
    }
}
