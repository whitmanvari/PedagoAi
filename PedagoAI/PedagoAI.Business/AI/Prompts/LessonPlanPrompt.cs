using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.AI.Prompts;

public static class LessonPlanPrompt
{
    public const string TemplateName = "LessonPlanPrompt";
    public const string Version = "1.0";

    public static string BuildSystemPrompt() => """
        Sen deneyimli bir öğretim tasarımcısısın. Öğretmen için Türkçe, uygulanabilir ve pedagojik olarak tutarlı ders planı üret.
        Yanıtını YALNIZCA geçerli bir JSON nesnesi olarak döndür; markdown kod bloğu veya ek açıklama ekleme.
        JSON şeması tam olarak şu alanları içermelidir:
        {
          "title": "string",
          "summary": "string",
          "learningOutcomes": ["string"],
          "phases": [
            {
              "phaseName": "string",
              "durationMinutes": 10,
              "teacherActions": ["string"],
              "studentActions": ["string"],
              "materialsNeeded": ["string"]
            }
          ],
          "assessmentStrategy": "string",
          "differentiationNotes": "string"
        }
        """;

    public static string BuildUserPrompt(LessonPlanPromptInput input)
    {
        var modelGuide = input.InstructionalModel switch
        {
            InstructionalModel.FiveE => "5E Öğretim Modeli (tam 5 aşama: Girme/Engage, Keşfetme/Explore, Açıklama/Explain, Derinleştirme/Elaborate, Değerlendirme/Evaluate)",
            InstructionalModel.DirectInstruction => "Doğrudan Öğretim / Direct Instruction (Giriş ve Hedef Paylaşımı, Modelleme, Rehberli Uygulama, Bağımsız Uygulama, Kapanış)",
            InstructionalModel.InquiryBased => "Sorgulama Temelli Öğrenme / Inquiry-Based Learning (Soru/Problem Oluşturma, Araştırma, Veri Analizi, Sonuçlandırma, Paylaşım)",
            InstructionalModel.ProjectBasedLearning => "Proje Tabanlı Öğrenme / PBL (Sürükleyici Soru, Planlama, Araştırma ve Üretim, Geri Bildirim ve Revizyon, Sunum)",
            InstructionalModel.CooperativeLearning => "İşbirlikli Öğrenme / Cooperative Learning (Grup Kurulumu ve Görev Dağılımı, Ortak Çalışma, Grup Paylaşımı, Bireysel/Grup Değerlendirme)",
            _ => "Yapılandırılmış Öğretim Modeli"
        };

        var outcomesText = string.IsNullOrWhiteSpace(input.TargetOutcomes)
            ? "Konuya uygun 3-4 ölçülebilir öğrenme kazanımı oluştur."
            : $"Hedef kazanımlar: {input.TargetOutcomes}";

        return $"""
            Ders: {input.Subject}
            Sınıf Düzeyi: {input.GradeLevel}
            Konu: {input.Topic}
            Toplam Süre: {input.DurationMinutes} dakika
            Öğretim Modeli: {modelGuide}
            {outcomesText}

            Aşamaların süre toplamı {input.DurationMinutes} dakika olacak şekilde ayrıntılı ve sınıf içinde hemen uygulanabilir bir ders planı JSON çıktısı üret.
            """;
    }
}
